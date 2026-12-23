using System;
using System.Collections.Generic;
using UnityEngine;
using HorrorFramework.Core;
using HorrorFramework.Player;

namespace HorrorFramework.Inventory
{
    /// <summary>
    /// Compact 6-slot hotbar inventory + collected story notes log.
    /// </summary>
    public class InventorySystem : MonoBehaviour
    {
        public const int MaxSlots = 6;

        [Header("Known Registries (for Save/Load restoration)")]
        [SerializeField] private List<ItemData> itemRegistry = new List<ItemData>();
        [SerializeField] private List<NoteData> noteRegistry = new List<NoteData>();

        private readonly ItemData[] _slots = new ItemData[MaxSlots];
        private readonly List<NoteData> _collectedNotes = new List<NoteData>();

        public int SelectedSlotIndex { get; private set; }
        public ItemData SelectedItem => _slots[SelectedSlotIndex];
        public IReadOnlyList<NoteData> CollectedNotes => _collectedNotes;

        public event Action OnInventoryChanged;
        public event Action<int> OnSelectionChanged;

        public void SetRegistries(List<ItemData> items, List<NoteData> notes)
        {
            itemRegistry = items ?? new List<ItemData>();
            noteRegistry = notes ?? new List<NoteData>();
        }

        public ItemData GetSlot(int index)
        {
            if (index < 0 || index >= MaxSlots) return null;
            return _slots[index];
        }

        public bool IsFull()
        {
            for (int i = 0; i < MaxSlots; i++)
            {
                if (_slots[i] == null) return false;
            }
            return true;
        }

        public bool AddItem(ItemData item)
        {
            if (item == null) return false;
            if (!itemRegistry.Contains(item)) itemRegistry.Add(item);

            for (int i = 0; i < MaxSlots; i++)
            {
                if (_slots[i] == null)
                {
                    _slots[i] = item;
                    OnInventoryChanged?.Invoke();
                    return true;
                }
            }

            GameManager.Instance?.ShowToast("Inventory full (6/6). Use an item to free space.");
            return false;
        }

        public bool HasItemType(ItemType type)
        {
            for (int i = 0; i < MaxSlots; i++)
            {
                if (_slots[i] != null && _slots[i].itemType == type) return true;
            }
            return false;
        }

        public bool HasItemId(string itemId)
        {
            for (int i = 0; i < MaxSlots; i++)
            {
                if (_slots[i] != null && _slots[i].itemId == itemId) return true;
            }
            return false;
        }

        public bool ConsumeItemType(ItemType type)
        {
            // Prefer selected slot first if it matches
            if (_slots[SelectedSlotIndex] != null && _slots[SelectedSlotIndex].itemType == type)
            {
                _slots[SelectedSlotIndex] = null;
                OnInventoryChanged?.Invoke();
                return true;
            }

            for (int i = 0; i < MaxSlots; i++)
            {
                if (_slots[i] != null && _slots[i].itemType == type)
                {
                    _slots[i] = null;
                    OnInventoryChanged?.Invoke();
                    return true;
                }
            }
            return false;
        }

        public bool ConsumeItemId(string itemId)
        {
            for (int i = 0; i < MaxSlots; i++)
            {
                if (_slots[i] != null && _slots[i].itemId == itemId)
                {
                    _slots[i] = null;
                    OnInventoryChanged?.Invoke();
                    return true;
                }
            }
            return false;
        }

        public void SelectSlot(int index)
        {
            if (index < 0 || index >= MaxSlots) return;
            SelectedSlotIndex = index;
            OnSelectionChanged?.Invoke(SelectedSlotIndex);
        }

        public void StepSelection(int delta)
        {
            int next = (SelectedSlotIndex + delta) % MaxSlots;
            if (next < 0) next += MaxSlots;
            SelectSlot(next);
        }

        public void UseSelectedItem(PlayerContext ctx)
        {
            ItemData item = SelectedItem;
            if (item == null || ctx == null) return;

            switch (item.itemType)
            {
                case ItemType.Battery:
                    if (ctx.Flashlight != null && ctx.Flashlight.Recharge(item.effectValue > 0f ? item.effectValue : 65f))
                    {
                        _slots[SelectedSlotIndex] = null;
                        OnInventoryChanged?.Invoke();
                    }
                    else
                    {
                        GameManager.Instance?.ShowToast("Flashlight battery is already full.");
                    }
                    break;

                case ItemType.Medkit:
                    if (ctx.Vitals != null && ctx.Vitals.Heal(Mathf.Max(1, Mathf.RoundToInt(item.effectValue))))
                    {
                        _slots[SelectedSlotIndex] = null;
                        OnInventoryChanged?.Invoke();
                    }
                    else
                    {
                        GameManager.Instance?.ShowToast("Health is already full.");
                    }
                    break;

                case ItemType.Fuse:
                    GameManager.Instance?.ShowToast("Insert this Fuse into the Generator Fuse Box.");
                    break;

                case ItemType.Key:
                    GameManager.Instance?.ShowToast("Use this Key on a matching locked door.");
                    break;

                default:
                    GameManager.Instance?.ShowToast($"{item.displayName}: {item.description}");
                    break;
            }
        }

        public void RecordNote(NoteData note)
        {
            if (note == null) return;
            if (!noteRegistry.Contains(note)) noteRegistry.Add(note);
            if (!_collectedNotes.Contains(note))
            {
                _collectedNotes.Add(note);
            }
        }

        public List<string> ExportItemIds()
        {
            var list = new List<string>(MaxSlots);
            for (int i = 0; i < MaxSlots; i++)
            {
                list.Add(_slots[i] != null ? _slots[i].itemId : string.Empty);
            }
            return list;
        }

        public List<string> ExportNoteIds()
        {
            var list = new List<string>(_collectedNotes.Count);
            foreach (var note in _collectedNotes)
            {
                if (note != null) list.Add(note.noteId);
            }
            return list;
        }

        public void ImportState(List<string> itemIds, List<string> noteIds)
        {
            for (int i = 0; i < MaxSlots; i++)
            {
                _slots[i] = null;
                if (itemIds != null && i < itemIds.Count && !string.IsNullOrEmpty(itemIds[i]))
                {
                    _slots[i] = FindItemById(itemIds[i]);
                }
            }

            _collectedNotes.Clear();
            if (noteIds != null)
            {
                foreach (string nid in noteIds)
                {
                    NoteData note = FindNoteById(nid);
                    if (note != null && !_collectedNotes.Contains(note))
                        _collectedNotes.Add(note);
                }
            }

            OnInventoryChanged?.Invoke();
        }

        private ItemData FindItemById(string id)
        {
            foreach (var item in itemRegistry)
            {
                if (item != null && item.itemId == id) return item;
            }
            return null;
        }

        private NoteData FindNoteById(string id)
        {
            foreach (var note in noteRegistry)
            {
                if (note != null && note.noteId == id) return note;
            }
            return null;
        }
    }
}
