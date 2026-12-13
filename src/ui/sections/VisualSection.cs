using HydraMenu.modules;
using UnityEngine;

namespace HydraMenu.ui.sections
{
	internal class VisualSection : Section
	{
		public VisualSection() : base("视觉") { }

		public override void Render()
		{
			Controls.FeatureToggle(ModuleManager.skipShhhAnimation, "跳过嘘声动画");
			Controls.FeatureToggle(ModuleManager.noSeekerAnimation, "跳过寻找者动画");
			Controls.FeatureToggle(ModuleManager.accurateDisconnectReason, "使用更准确的断开连接原因");

			Controls.FeatureToggle(ModuleManager.fullbright, "全亮");
			Controls.FeatureToggle(ModuleManager.showProtections, "显示守护天使保护");

			Controls.FeatureToggle(ModuleManager.alwaysVisibleChat, "聊天框始终可见");

			Controls.FeatureToggle(ModuleManager.showGhosts, "显示幽灵");
			Controls.FeatureToggle(ModuleManager.showGhostMessages, "显示幽灵的消息");

			Controls.FeatureToggle(ModuleManager.showAnonymousVotes, "显示匿名投票内容");
			Controls.FeatureToggle(ModuleManager.realtimeVotes, "实时显示票数");
		}
	}
}