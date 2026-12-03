namespace FanCLI.Core
{
    public static class ElementHelper
    {
        public static void ApplyRelativePositioning(ElementBase element)
        {
            if (element.Parent == null)
            {
                return;
            }
            element.StartRowNumber = element.Parent.StartRowNumber + element.RelativeRowNumber;
            element.StartColumnNumber = element.Parent.StartColumnNumber + element.RelativeColumnNumber;
        }

        public static void ApplyRelativeSizing(ElementBase element)
        {
            if (element.Parent == null)
            {
                return;
            }
            element.Width = (int)(element.Parent.Width * element.RelativeWidth);
            element.Height = (int)(element.Parent.Height * element.RelativeHeight);
        }
    }
}