using FanCLI.Core;

namespace FanCLI.Layouts
{
    public class Canvas : LayoutBase
    {
        public char BackgroundTextureCharacter = ' ';
        public Canvas(int startRowNumber, int startColumnNumber, int width, int height) : base(startRowNumber, startColumnNumber, width, height)
        {
        }

        public override void ApplyLayout()
        {
            foreach (var element in Children)
            {
                ElementHelper.ApplyRelativePositioning(element);
            }
        }

        protected override void RenderSelfOnBuffer(char[] buffer, int rowNumber)
        {
            for (int i = StartColumnNumber; i < EndColumnNumber; i++)
            {
                buffer[i] = BackgroundTextureCharacter;
            }
        }
    }
}