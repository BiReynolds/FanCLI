using FanCLI.Core;
using FanCLI.Layouts;

namespace FanCLI.Examples
{
    public class SandboxRoot : Canvas
    {
        public SandboxRoot(int startColumnNumber, int startRowNumber, int width, int height) : base(startColumnNumber, startRowNumber, width, height)
        {
            BackgroundTextureCharacter = '*';
        }
    }
}