namespace J4asper.NetCord.Extensions.Constants;

/// <summary>
/// Limits for Discord's components. Lengths are in characters.
/// </summary>
// https://docs.discord.com/developers/components/reference
public static class DiscordComponentLimits
{
    /// <summary>Limits shared by all components with a custom ID</summary>
    public static class CustomId
    {
        public const int MinLength = 1;
        public const int MaxLength = 100;
    }

    public static class Message
    {
        /// <summary>Total components in a Components V2 message, nested ones included</summary>
        public const int MaxComponents = 40;

        /// <summary>Top-level action rows in a message without the Components V2 flag</summary>
        public const int LegacyMaxActionRows = 5;

        /// <summary>Total characters of all text displays in a message</summary>
        public const int TextDisplayMaxTotalLength = 4000;
    }

    // https://docs.discord.com/developers/interactions/receiving-and-responding#interaction-response-object-modal
    public static class Modal
    {
        public const int TitleMaxLength = 45;
        public const int MinComponents = 1;
        public const int MaxComponents = 5;

        /// <summary>Total characters of all text displays in a modal</summary>
        public const int TextDisplayMaxTotalLength = 4000;
    }

    public static class ActionRow
    {
        /// <summary>Buttons and overflow menus combined; a select menu takes up the whole row on its own</summary>
        public const int MaxComponents = 5;
    }

    public static class Button
    {
        public const int LabelMaxLength = 80;
        public const int UrlMaxLength = 512;
    }

    /// <summary>Limits for string, user, role, mentionable and channel select menus</summary>
    public static class SelectMenu
    {
        public const int PlaceholderMaxLength = 150;
        /// <summary>0 is only accepted when the component is not required; required defaults to true</summary>
        public const int MinValuesLowerBound = 0;
        public const int MinValuesUpperBound = 25;
        public const int MaxValuesUpperBound = 25;
    }

    public static class StringSelect
    {
        public const int MaxOptions = 25;
        public const int OptionLabelMaxLength = 100;
        public const int OptionValueMaxLength = 100;
        public const int OptionDescriptionMaxLength = 100;
    }

    public static class TextInput
    {
        public const int MinLengthLowerBound = 0;
        public const int MinLengthUpperBound = 4000;
        public const int MaxLengthLowerBound = 1;
        public const int MaxLengthUpperBound = 4000;
        public const int ValueMaxLength = 4000;
        public const int PlaceholderMaxLength = 100;
    }

    public static class Section
    {
        public const int MinComponents = 1;
        public const int MaxComponents = 3;
    }

    public static class TextDisplay
    {
        public const int ContentMaxLength = 4000;
    }

    public static class Thumbnail
    {
        public const int DescriptionMaxLength = 1024;
    }

    public static class MediaGallery
    {
        public const int MinItems = 1;
        public const int MaxItems = 10;
        public const int ItemDescriptionMaxLength = 1024;
    }

    public static class Container
    {
        public const int AccentColorMinValue = 0x000000;
        public const int AccentColorMaxValue = 0xFFFFFF;
    }

    public static class Label
    {
        public const int LabelMaxLength = 45;
        public const int DescriptionMaxLength = 100;
    }

    public static class FileUpload
    {
        /// <summary>0 is only accepted when the component is not required; required defaults to true</summary>
        public const int MinValuesLowerBound = 0;
        public const int MinValuesUpperBound = 10;
        public const int MaxValuesUpperBound = 10;
        public const int MaxFileTypes = 10;
    }

    public static class RadioGroup
    {
        public const int MinOptions = 2;
        public const int MaxOptions = 10;
        public const int OptionLabelMaxLength = 100;
        public const int OptionValueMaxLength = 100;
        public const int OptionDescriptionMaxLength = 100;
    }

    public static class CheckboxGroup
    {
        public const int MinOptions = 1;
        public const int MaxOptions = 10;
        public const int MinValuesLowerBound = 0;
        public const int MinValuesUpperBound = 10;
        public const int MaxValuesLowerBound = 1;
        public const int MaxValuesUpperBound = 10;
        public const int OptionLabelMaxLength = 100;
        public const int OptionValueMaxLength = 100;
        public const int OptionDescriptionMaxLength = 100;
    }

    public static class Collapsible
    {
        public const int MinItems = 1;
        public const int MaxItems = 10;
        public const int ItemLabelMinLength = 1;
        public const int ItemLabelMaxLength = 100;
        public const int ItemDescriptionMinLength = 1;
        public const int ItemDescriptionMaxLength = 100;
        public const int ItemMinComponents = 1;
    }

    public static class OverflowMenu
    {
        public const int MinGroups = 1;
        public const int MaxGroups = 8;
        public const int GroupLabelMinLength = 1;
        public const int GroupLabelMaxLength = 80;
        public const int GroupMinItems = 1;
        public const int GroupMaxItems = 8;

        /// <summary>Menu action items across all groups combined</summary>
        public const int MaxTotalItems = 8;
    }

    public static class MenuActionItem
    {
        public const int LabelMinLength = 1;
        public const int LabelMaxLength = 80;
        public const int DescriptionMinLength = 1;
        public const int DescriptionMaxLength = 100;
        public const int UrlMaxLength = 512;
    }

    public static class ColorPicker
    {
        public const int MinValue = 0x000000;
        public const int MaxValue = 0xFFFFFF;
    }
}
