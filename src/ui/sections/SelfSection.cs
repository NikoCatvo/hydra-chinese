using AmongUs.Data;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using Hazel;
using HydraMenu.assets;
using HydraMenu.modules;
using HydraMenu.network;
using InnerNet;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HydraMenu.ui.sections
{
	internal class SelfSection : Section
	{
		public SelfSection() : base("自身") { }

		public override void Render()
		{
			if(PlayerControl.LocalPlayer == null || PlayerControl.LocalPlayer.Data == null)
			{
				GUILayout.Label("你当前不在对局中，这些选项将无法使用。");
			}
			else
			{
				GUILayout.Label($"角色：{Lang.Tr(PlayerControl.LocalPlayer.Data.RoleType)}");
			}

			Controls.FeatureToggle(ModuleManager.alwaysShowTaskAnimations, "始终显示任务动画");
			Controls.FeatureToggle(ModuleManager.immortality, "无敌");
			Controls.FeatureToggle(ModuleManager.noLadderCooldown, "无梯子冷却");
			Controls.FeatureToggle(ModuleManager.noZiplineCooldown, "无滑索冷却");
			Controls.FeatureToggle(ModuleManager.unlimitedMeetings, "无限会议");
			Controls.FeatureToggle(ModuleManager.updateStatsFreeplay, "在自由模式中更新数据");

			if(GUILayout.Button("召开会议"))
			{
				Utilities.AttemptStartMeeting(PlayerControl.LocalPlayer, null);
			}

			if(GUILayout.Button("完成所有任务"))
			{
				PlayerControl.LocalPlayer.StartCoroutine(CompleteAllTasks().WrapToIl2Cpp());
			}

			GUILayout.Label("任务动画：");
			GUILayout.BeginHorizontal();
			if(GUILayout.Button("开始医疗扫描"))
			{
				SetScanner(true);
			}

			if(GUILayout.Button("结束医疗扫描"))
			{
				SetScanner(false);
			}
			GUILayout.EndHorizontal();

			Dictionary<string, TaskTypes> animations = MapAssets.GetAnimations();
			Controls.DrawButtonCell(animations, PlayAnimation, 2);

			GUILayout.Space(5);
			GUILayout.Label("外观控制：");
			if(GUILayout.Button("随机外观"))
			{
				if(AmongUsClient.Instance.AmConnected)
				{
					Utilities.RandomizePlayer(true);

					Hydra.notifications.Send("随机外观", "本局你的外观已随机化。", 5);
				}
				else
				{
					Utilities.RandomizePlayer();

					Hydra.notifications.Send("随机外观", "你的名字和外观已随机化。", 5);
				}
			}

			if(GUILayout.Button("随机颜色"))
			{
				PlayerControl.LocalPlayer.CmdCheckColor((byte)Utilities.GetRandomUnusedColor());
			}

			if(GUILayout.Button("恢复外观"))
			{
				PlayerControl.LocalPlayer.CmdCheckColor(DataManager.Player.Customization.Color);
				PlayerControl.LocalPlayer.RpcSetHat(DataManager.Player.Customization.Hat);
				PlayerControl.LocalPlayer.RpcSetVisor(DataManager.Player.Customization.Visor);
				PlayerControl.LocalPlayer.RpcSetSkin(DataManager.Player.Customization.Skin);
				PlayerControl.LocalPlayer.RpcSetPet(DataManager.Player.Customization.Pet);
			}
		}

		private IEnumerator CompleteAllTasks()
		{
			if(PlayerControl.LocalPlayer == null)
			{
				Hydra.notifications.Send("任务终结者", "该选项只能在游戏内使用。");
				yield break;
			}

			Il2CppSystem.Collections.Generic.List<PlayerTask> allTasks = PlayerControl.LocalPlayer.myTasks;

			Hydra.Log.LogInfo("Completing all tasks...");
			foreach(PlayerTask task in allTasks)
			{
				if(task.IsComplete)
				{
					Hydra.Log.LogInfo($"Task {task.Id} has already been completed, skipping");
					continue;
				}

				Hydra.Log.LogInfo($"Sent CompleteTask RPC for task {task.Id}");
				PlayerControl.LocalPlayer.RpcCompleteTask(task.Id);

				// If we want to complete more than six tasks then a delay needs to be implemented
				// otherwise the vanilla anticheat will kick us for violating ratelimits
				yield return Effects.Wait(0.05f);
			}

			Hydra.notifications.Send("任务终结者", "你的所有任务已完成。", 5);
		}

		private void SetScanner(bool scanning)
		{
			if(PlayerControl.LocalPlayer == null)
			{
				Hydra.notifications.Send("设置扫描仪", "该选项只能在游戏内使用。");
				return;
			}

			bool hasAnticheat = Utilities.IsAnticheatPresent();
			if(hasAnticheat && AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Started)
			{
				Hydra.notifications.Send("设置扫描仪", "需要游戏已经开始，该功能才能生效。");
				return;
			}

			bool isDead = PlayerControl.LocalPlayer.Data.IsDead;
			if(hasAnticheat && isDead)
			{
				Hydra.notifications.Send("设置扫描仪", "死亡状态下无法播放医疗舱动画。");
			}

			BatchedMessage batch = new BatchedMessage();

			// The SetScanner RPC handler has a check to prevent the scanner animation from playing if the player is dead
			// If we are in a host-authoritative lobby, then temporarily revive ourselves so we can play the animation
			if(!hasAnticheat && isDead)
			{
				PlayerControl.LocalPlayer.Data.IsDead = false;
				batch.QueueDataFlag(PlayerControl.LocalPlayer.Data);

				batch.QueueSetScanner(PlayerControl.LocalPlayer, scanning);

				PlayerControl.LocalPlayer.Data.IsDead = true;
				batch.QueueDataFlag(PlayerControl.LocalPlayer.Data);
			}
			else
			{
				batch.QueueSetScanner(PlayerControl.LocalPlayer, scanning);
			}

			batch.FinishBatch();
		}

		private void PlayAnimation(TaskTypes task)
		{
			if(PlayerControl.LocalPlayer == null)
			{
				Hydra.notifications.Send("播放动画", "该选项只能在游戏内使用。");
				return;
			}

			if(ShipStatus.Instance == null)
			{
				Hydra.notifications.Send("播放动画", "需要存在 ShipStatus 实例，该功能才能生效。");
				return;
			}

			if(Utilities.IsAnticheatPresent() && AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Started)
			{
				Hydra.notifications.Send("播放动画", "需要游戏已经开始，该功能才能生效。");
				return;
			}

			BatchedMessage batch = new BatchedMessage(SendOption.None);
			batch.QueuePlayAnimation(PlayerControl.LocalPlayer, task);
			batch.FinishBatch();
		}
	}
}