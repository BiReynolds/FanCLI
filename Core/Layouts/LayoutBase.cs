using FanCLI.Core;

namespace FanCLI.Layouts
{
    public abstract class LayoutBase : ElementBase
    {
        public LayoutBase() : base() {}
        public LayoutBase(int startColumnNumber, int startRowNumber, int width, int height) : base(startColumnNumber, startRowNumber, width, height) {}
        public abstract void ApplyLayout();
    }
}