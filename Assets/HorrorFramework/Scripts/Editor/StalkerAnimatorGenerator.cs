#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace HorrorFramework.EditorTools
{
    /// <summary>
    /// Generates a ready-to-use AnimatorController with all Stalker/Ampas/Overseer states and transitions.
    /// Simply drag free Mixamo animation clips into Idle, Walk, RunChase, Attack, PullFromLocker, and Jumpscare!
    /// </summary>
    public static class StalkerAnimatorGenerator
    {
        private const string AnimDir = "Assets/HorrorFramework/Animations";
        private const string ControllerPath = AnimDir + "/StalkerAnimator.controller";

        [MenuItem("Tools/Horror Game/Generate Default Stalker Animator Controller", priority = 20)]
        public static AnimatorController GenerateController()
        {
            if (!Directory.Exists(AnimDir)) Directory.CreateDirectory(AnimDir);

            AnimatorController existing = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (existing != null)
            {
                Debug.Log("[StalkerAnimatorGenerator] AnimatorController already exists at " + ControllerPath);
                Selection.activeObject = existing;
                return existing;
            }

            AnimatorController ctrl = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            ctrl.AddParameter("Speed", AnimatorControllerParameterType.Float);
            ctrl.AddParameter("IsChasing", AnimatorControllerParameterType.Bool);
            ctrl.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
            ctrl.AddParameter("PullFromLocker", AnimatorControllerParameterType.Trigger);
            ctrl.AddParameter("Jumpscare", AnimatorControllerParameterType.Trigger);

            AnimatorStateMachine sm = ctrl.layers[0].stateMachine;
            AnimatorState idle = sm.AddState("Idle", new Vector3(240, 60, 0));
            AnimatorState walk = sm.AddState("Walk", new Vector3(480, 60, 0));
            AnimatorState runChase = sm.AddState("RunChase", new Vector3(720, 60, 0));
            AnimatorState attack = sm.AddState("Attack", new Vector3(480, 200, 0));
            AnimatorState pullLocker = sm.AddState("PullFromLocker", new Vector3(720, 200, 0));
            AnimatorState jumpscare = sm.AddState("Jumpscare", new Vector3(240, 200, 0));

            sm.defaultState = idle;

            // Locomotion transitions
            var tIdleWalk = idle.AddTransition(walk);
            tIdleWalk.hasExitTime = false;
            tIdleWalk.AddCondition(AnimatorConditionMode.Greater, 0.25f, "Speed");

            var tWalkIdle = walk.AddTransition(idle);
            tWalkIdle.hasExitTime = false;
            tWalkIdle.AddCondition(AnimatorConditionMode.Less, 0.2f, "Speed");

            var tWalkRun = walk.AddTransition(runChase);
            tWalkRun.hasExitTime = false;
            tWalkRun.AddCondition(AnimatorConditionMode.If, 0f, "IsChasing");

            var tRunWalk = runChase.AddTransition(walk);
            tRunWalk.hasExitTime = false;
            tRunWalk.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsChasing");

            // AnyState -> Action triggers
            var tAtk = sm.AddAnyStateTransition(attack);
            tAtk.hasExitTime = false;
            tAtk.AddCondition(AnimatorConditionMode.If, 0f, "Attack");
            var tAtkBack = attack.AddTransition(idle);
            tAtkBack.hasExitTime = true;
            tAtkBack.exitTime = 0.9f;

            var tPull = sm.AddAnyStateTransition(pullLocker);
            tPull.hasExitTime = false;
            tPull.AddCondition(AnimatorConditionMode.If, 0f, "PullFromLocker");
            var tPullBack = pullLocker.AddTransition(idle);
            tPullBack.hasExitTime = true;
            tPullBack.exitTime = 0.9f;

            var tJump = sm.AddAnyStateTransition(jumpscare);
            tJump.hasExitTime = false;
            tJump.AddCondition(AnimatorConditionMode.If, 0f, "Jumpscare");

            EditorUtility.SetDirty(ctrl);
            AssetDatabase.SaveAssets();
            Debug.Log("[StalkerAnimatorGenerator] Generated StalkerAnimator.controller at " + ControllerPath);
            Selection.activeObject = ctrl;
            return ctrl;
        }
    }
}
#endif
