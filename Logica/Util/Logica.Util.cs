using System;

namespace Logica.Util
{
	public static class LogicaUtil
	{
		// 🔹 Ejemplo: cálculo del IVA (puedes usarlo en facturas)
		public static decimal CalcularIVA(decimal subtotal, decimal porcentaje = 12)
		{
			return Math.Round(subtotal * (porcentaje / 100), 2);
		}

		// 🔹 Ejemplo: generar un código aleatorio para reservas
		public static string GenerarCodigoReserva()
		{
			return $"RES-{Guid.NewGuid().ToString().Substring(0, 6).ToUpper()}";
		}

		// 🔹 Ejemplo: validar email (simple)
		public static bool EsEmailValido(string email)
		{
			return email.Contains("@") && email.Contains(".");
		}
	}
}
