namespace FanCLI.Core.BasicElements
{
    public class Label : ElementBase
    {
        public bool IsBold; 
        public bool IsItalic;
        public char[] Text;
        public Label(string text, bool isBold = false, bool isItalic = false)
        {
            IsBold = isBold;
            IsItalic = isItalic;
            Text = text.ToCharArray();
        }

        protected override void RenderSelfOnBuffer(char[] buffer, int rowNumber)
        {
            for (int i = StartColumnNumber; i < EndColumnNumber; i++)
            {
                if (i < Text.Length)
                {
                    buffer[i] = Text[i];
                }
                else
                {
                    buffer[i] = ' ';
                }
            }
        }
    }
}