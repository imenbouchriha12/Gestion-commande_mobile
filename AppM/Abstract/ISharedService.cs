using System;


namespace AppM.Abstract
{
    public interface ISharedService
    {
        void Add<T>(string key, T value) where T : class;

        T GetValue<T>(string key) where T : class;
    }
}
