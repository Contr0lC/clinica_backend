namespace Infrastructure.Services.Builders
{
    public class ForgotPasswordEmailBuilder
    {
        public string Build(string token)
        {
            var currentYear = DateTime.Now.Year;
            string resetUrl = $"https://ritaweb-3d942.web.app/auth/reset-password?token={token}";
            
            return $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; border-radius: 10px; overflow: hidden; box-shadow: 0 5px 15px rgba(0,0,0,0.2); background-color: #ffffff;'>
                    <div style='background-color: #2b2191; padding-top: 12px; padding-bottom: 5px; text-align: center;'>
                        <h3 style='color: #ffffff; margin: 5px;'>Unidad Educativa Fiscal</h3>
                        <h1 style='color: #ffffff; margin: 0;'>Rita Lecumberri</h1>      	
                        <p style='color: #cfd8dc; font-size: 12px;'>Desde 1906, formando generaciones</p>
                    </div>
                    <div style='padding: 30px; text-align: center;'>
                        <h3 style='color: #0A3E77;'>¿Olvidaste tu contraseña?</h3>
                        <p style='color: #555; font-size: 16px;'>Hemos recibido una solicitud para restablecer tu contraseña.</p>
                        <p style='margin: 25px 0;'>
                            <a href='{resetUrl}' style='display: inline-block; padding: 14px 28px; font-size: 18px; background-color: #2b2191; color: #ffffff; text-decoration: none; border-radius: 6px; font-weight: bold;'>
                                Restablecer Contraseña
                            </a>
                        </p>
                        <p style='color: #777; font-size: 14px;'>Si no solicitaste este cambio, ignora este mensaje.</p>
                    </div>
                    <div style='background-color: #f5f5f5; padding: 15px; text-align: center; font-size: 12px; color: #777;'>
                        <p>Soporte Técnico</p>
                        <p>© {currentYear} Rita Lecumberri. Todos los derechos reservados.</p>
                    </div>
                </div>";
        }
    }
}
