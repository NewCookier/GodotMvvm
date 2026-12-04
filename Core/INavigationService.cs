using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public interface INavigationService
    {
        void NavigateTo<TViewModel>(object? parameter = null) where TViewModel : class;
        void GoBack();
    }
}
