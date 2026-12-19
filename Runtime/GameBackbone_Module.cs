
namespace GBB
{
    internal class GameBackbone_Module : AGameModule
    {
        public override AHierarchyAspect MainAspects_InitAndGet()
        {
            mainAspect = new A_MainGameBackbone();

            return mainAspect;
        }
    }
}
