using Azure;
using BCrypt.Net;
using GlobalAid.Shared.BL;
using GlobalAid.Shared.Helpers;
using GlobalAid.Shared.Models.Request;
using GlobalAid.Shared.Models.Response;
using GlobalAid.Shared.MVVM;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.DependencyInjection;
using System.Text.RegularExpressions;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace GlobalAid.Shared.ViewModels
{
    public class LoginVModel : ViewModelBase
    {
        #region Constructor  
        readonly SeguridadBL Seguridad;
        NavViewModel Nav = new NavViewModel();
        public LoginVModel()
        {
            this.Seguridad = new SeguridadBL();
          
        }
        #endregion

        #region Propiedades
        private UsuarioRequest usuarioCredencial  = new UsuarioRequest();
        public UsuarioRequest Data { get => usuarioCredencial; set => Set(ref usuarioCredencial, value); }

        public string Mensaje { get; set; } = string.Empty;

        public string CurrentKey { get; set; }

        public bool NextFlag { get; set; } = false;

        public Action<string, bool>? ShowMessage { get; set; }

        public string NewKey { get; set; } = string.Empty;
        public string NewKeyConfirm { get; set; } = string.Empty;

        #endregion

        #region Comandos
        RelayCommand autenticarCommand = null;
        public RelayCommand AutenticarCommand
        {
            get => autenticarCommand ?? (autenticarCommand = new RelayCommand(async () =>
            {
                this.Procesando = true;
                this.MensajeProcesando = "Verificando información";
                this.ExisteError = false;

                await Task.Delay(1000);
                var autenticado = await this.Seguridad.IniciarSesion(Data);
                if (autenticado != null && autenticado.Exito && autenticado.data != null)
                {
                    Mensaje = $"Bienvenido {autenticado.data.Nombre}";
                    this.MensajeError = string.Empty;
                    Nav.NavigateToHomeCommand.Execute();
                }
                else
                {
                    this.MensajeError = autenticado?.Mensaje ?? "Error de conexión con el nodo de borde";
                    this.ExisteError = true;
                }
                this.Procesando = false;
            }));
        }

        RelayCommand verificarKeyCommand = null;
        public RelayCommand VerificarKeyCommand
        {
            get => verificarKeyCommand ?? (verificarKeyCommand = new RelayCommand(async () =>
            {
                this.Procesando = true;
                this.MensajeProcesando = "Verificando información";
                this.ExisteError = false;


                bool passwordValido = BCrypt.Net.BCrypt.Verify(CurrentKey, SharedValues.Key);

                if (passwordValido)
                {
                    NextFlag = true;
                    ShowMessage?.Invoke("Contraseña validada con éxito.", true);
                    Mensaje = "Contraseña validada con éxito.";
                }
                else {
                    NextFlag = false;
                    ShowMessage?.Invoke("Contraseña incorrecta, verifique..", false);
                    Mensaje ="Contraseña incorrecta, verifique.";
                }

            }));
        }

        RelayCommand cambioKeyCommand = null;
        public RelayCommand CambioKeyCommand
        {
            get => cambioKeyCommand ?? (cambioKeyCommand = new RelayCommand(async () =>
            {
                this.Procesando = true;
                this.MensajeProcesando = "Verificando información";
                this.ExisteError = false;

                // 1. Validar coincidencia
                if (NewKey != NewKeyConfirm)
                {
                    ShowMessage?.Invoke("Las contraseñas no coinciden.", false);
                    Mensaje = "Las contraseñas no coinciden.";
                    this.ExisteError = true;
                    this.Procesando = false;
                    return;
                }

                // 2. Validar complejidad
                if (!ValidarComplejidad(NewKey))
                {
                    ShowMessage?.Invoke("La contraseña debe tener al menos 8 caracteres, una mayúscula, un número y un carácter especial.", false);
                    Mensaje = "La contraseña no cumple con la política de seguridad.";
                    this.ExisteError = true;
                    this.Procesando = false;
                    return;
                }

                // 3. Hash seguro
                string hashedKey = BCrypt.Net.BCrypt.HashPassword(NewKey);

                // 4. Llamada al servicio
                await Task.Delay(1000);
                var response = await this.Seguridad.CambiarContrasena(hashedKey);
                if (response != null && response.Exito && response.data != null)
                {
                    ShowMessage?.Invoke("Contraseña cambiada con éxito.", true);
                    Mensaje = "Contraseña cambiada con éxito.";
                }
                else
                {
                    this.MensajeError = response?.Mensaje ?? "Error de conexión con el nodo de borde";
                    this.ExisteError = true;
                }

                this.Procesando = false;
            }));
        }

        // Método reutilizable de validación
        // Método reutilizable de validación
        public bool ValidarComplejidad(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 8) return false;
            var hasUpper = new Regex(@"[A-Z]+");
            var hasNumber = new Regex(@"[0-9]+");
            var hasChar = new Regex(@"[!@#$%^&*()_+=\[{\]};:<>|./?,-]");

            return hasUpper.IsMatch(password) && hasNumber.IsMatch(password) && hasChar.IsMatch(password);
        }



        #endregion
    }
}
