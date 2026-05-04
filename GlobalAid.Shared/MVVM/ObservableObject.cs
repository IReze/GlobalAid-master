using System.ComponentModel;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace GlobalAid.Shared.MVVM
{
    public class ObservableObject : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected bool Set<T>(ref T respaldoValor, T valor, [CallerMemberName] string nombrePropiedad = "", Action accionCambio = null)
        {
            if (EqualityComparer<T>.Default.Equals(respaldoValor, valor))
                return false;
            respaldoValor = valor;
            accionCambio?.Invoke();
            NotificaCambio(nombrePropiedad);
            return true;
        }

        protected void NotificaCambio([CallerMemberName] string nombrePropiedad = "")
        {
            if (this.PropertyChanged == null)
                return;
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombrePropiedad));
        }

        protected virtual void NotificaCambio<T>(Expression<Func<T>> propertyExpression)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(((propertyExpression.Body as MemberExpression)?.Member as PropertyInfo)?.Name));
        }
    }
}
