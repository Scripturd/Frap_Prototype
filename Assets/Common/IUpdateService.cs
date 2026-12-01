using System;

namespace Frap
{
    public interface IUpdateService
    {
        event Action OnUpdate;
    }
}