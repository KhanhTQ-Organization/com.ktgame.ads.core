#if !ODIN_INSPECTOR
using System;

// Thay thế tối thiểu các attribute Odin dùng trong settings ads,
// để package compile được ở project không cài Odin. Không có tác dụng hiển thị.
namespace Sirenix.OdinInspector
{
	internal enum ButtonSizes { Small, Medium, Large, Gigantic }

	internal enum SdfIconType { None, CodeSlash }

	[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
	internal sealed class TabGroupAttribute : Attribute { public TabGroupAttribute(string tab) { } }

	[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
	internal sealed class FoldoutGroupAttribute : Attribute { public FoldoutGroupAttribute(string group) { } }

	[AttributeUsage(AttributeTargets.All)]
	internal sealed class TitleAttribute : Attribute
	{
		public bool Bold;
		public TitleAttribute(string title) { }
	}

	[AttributeUsage(AttributeTargets.All)]
	internal sealed class PropertySpaceAttribute : Attribute
	{
		public float SpaceBefore;
		public float SpaceAfter;
	}

	[AttributeUsage(AttributeTargets.All)]
	internal sealed class ListDrawerSettingsAttribute : Attribute
	{
		public bool ShowIndexLabels;
		public bool AddCopiesLastElement;
		public bool Expanded;
	}

	[AttributeUsage(AttributeTargets.All)]
	internal sealed class MinValueAttribute : Attribute { public MinValueAttribute(double value) { } }

	[AttributeUsage(AttributeTargets.Method)]
	internal sealed class ButtonAttribute : Attribute
	{
		public SdfIconType Icon;
		public ButtonAttribute(string name, ButtonSizes size) { }
	}

	[AttributeUsage(AttributeTargets.All)]
	internal sealed class ReadOnlyAttribute : Attribute { }

	[AttributeUsage(AttributeTargets.All)]
	internal sealed class EnumPagingAttribute : Attribute { }

	[AttributeUsage(AttributeTargets.All)]
	internal sealed class LabelTextAttribute : Attribute { public LabelTextAttribute(string text) { } }

	[AttributeUsage(AttributeTargets.All)]
	internal sealed class CustomValueDrawerAttribute : Attribute { public CustomValueDrawerAttribute(string method) { } }

	[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
	internal sealed class ShowIfAttribute : Attribute { public ShowIfAttribute(string condition) { } }

	[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
	internal sealed class HideIfAttribute : Attribute { public HideIfAttribute(string condition) { } }
}
#endif
