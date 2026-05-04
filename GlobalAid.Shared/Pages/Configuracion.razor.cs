using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using GlobalAid.Shared.ViewModels;
using GlobalAid.Shared.Locator;


namespace GlobalAid.Shared.Pages
{
    public partial class Configuracion : ComponentBase
    {
        public LoginVModel vw = new LoginVModel();


        protected override void OnInitialized()
        {
            // Suscribirse a los cambios del ViewModel para que la UI se actualice
            vw.PropertyChanged += (sender, e) => StateHasChanged();

            vw.ShowMessage = (msg, success) =>
            {
                toastMessage = msg;
                toastSuccess = success;
                showToast = true;
                StateHasChanged();
            };


        }

        private string? toastMessage;
        private bool toastSuccess;
        private bool showToast;


        public async Task Verificar()
        {
            vw.VerificarKeyCommand.Execute();

            // Espera un poco para que se actualicen las propiedades del ViewModel
            await Task.Delay(100);

            if (vw.NextFlag)
            {
                // Contraseña correcta → pasar al paso 2
                paso = 2;
            }
            else
            {
                // Contraseña incorrecta → quedarse en el paso 1
                paso = 1;
            }

            StateHasChanged();
        }



        private void HideToast()
        {
            showToast = false;
            StateHasChanged();
        }

        private async Task ConfirmarCambio()
        {
            vw.CambioKeyCommand.Execute();

            await Task.Delay(100);

            if (!vw.ExisteError)
            {
                paso = 3; // éxito
            }
            else
            {
                paso = 2; // se queda mostrando error
            }

            StateHasChanged();
        }

        // Helpers para fortaleza visual
        private string GetStrengthClass(string password)
        {
            if (string.IsNullOrEmpty(password)) return "weak";
            if (password.Length < 8) return "weak";
            if (vw.ValidarComplejidad(password)) return "strong";
            return "medium";
        }

        private string GetStrengthLabel(string password)
        {
            if (string.IsNullOrEmpty(password)) return "Fortaleza";
            if (password.Length < 8) return "Débil";
            if (vw.ValidarComplejidad(password)) return "Fuerte";
            return "Media";
        }




        // 0 = cerrado | 1 = verificar | 2 = nueva pass | 3 = éxito
        private int paso = 0;

        private void IniciarFlujo() => paso = 1;
        private void AvanzarPaso() => paso = 2;  // Aquí va la lógica de verificación real
        private void RegresarPaso() => paso = 1;
       // private void ConfirmarCambio() => paso = 3; // Aquí va el guardado real
        private void CerrarTodo() => paso = 0;
    }
}