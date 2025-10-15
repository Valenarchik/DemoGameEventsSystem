using UnityEngine;

namespace TheRevenantsAge
{
    public interface ILog
    {
        public void Info(string massage);
        public void Warning(string massage);
        public void Error(string massage);
    }

    public class UnityLog: ILog
    {
        public void Info(string massage)
        {
            Debug.Log(massage);
        }

        public void Warning(string massage)
        {
            Debug.LogWarning(massage);
        }

        public void Error(string massage)
        {
            Debug.LogError(massage);
        }
    }
}