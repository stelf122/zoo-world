namespace ZooWorld.Common
{
    public interface IRandomService
    {
        float Range(float min, float max);
        int Range(int minInclusive, int maxExclusive);
    }
}