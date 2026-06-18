using System;

namespace ServicioLavanderia
{
    public class ServicioLavanderia
    {
        private string cliente;
        private string tipoServicio;
        private double kilos;
        private bool urgente;

        public ServicioLavanderia()
        {
            cliente = "";
            tipoServicio = "";
            kilos = 0;
            urgente = false;
        }

        public ServicioLavanderia(string cliente, string tipoServicio, double kilos, bool urgente)
        {
            this.cliente = cliente;
            this.tipoServicio = tipoServicio;
            this.kilos = kilos;
            this.urgente = urgente;
        }

        ~ServicioLavanderia()
        {
        }

        public string Cliente
        {
            get { return cliente; }
            set { cliente = value; }
        }

        public string TipoServicio
        {
            get { return tipoServicio; }
            set { tipoServicio = value; }
        }

        public double Kilos
        {
            get { return kilos; }
            set { kilos = value; }
        }

        public bool Urgente
        {
            get { return urgente; }
            set { urgente = value; }
        }

        public double ObtenerPrecioPorKilo()
        {
            double precio = 0;

            if (tipoServicio == "Lavado")
            {
                precio = 18;
            }
            else if (tipoServicio == "Secado")
            {
                precio = 15;
            }
            else if (tipoServicio == "Planchado")
            {
                precio = 22;
            }
            else if (tipoServicio == "Lavado y Secado")
            {
                precio = 30;
            }

            return precio;
        }

        public double CalcularSubtotal()
        {
            double precio = ObtenerPrecioPorKilo();
            double subtotal = kilos * precio;

            return subtotal;
        }

        public double CalcularSubtotal(double precioPorKilo)
        {
            double subtotal = kilos * precioPorKilo;

            return subtotal;
        }

        public double CalcularSubtotal(double precioPorKilo, double cantidadKilos)
        {
            double subtotal = precioPorKilo * cantidadKilos;

            return subtotal;
        }

        public double CalcularCargoUrgente(double subtotal)
        {
            double cargo = 0;

            if (urgente == true)
            {
                cargo = subtotal * 0.20;
            }

            return cargo;
        }

        public double CalcularTotal(double subtotal, double cargoUrgente)
        {
            double total = subtotal + cargoUrgente;

            return total;
        }

        public void AplicarDescuento(ref double total)
        {
            if (kilos >= 10)
            {
                total = total - (total * 0.10);
            }
        }

        public void ObtenerDatosServicio(out double precioPorKilo, out double subtotal, out double cargoUrgente, out double total)
        {
            precioPorKilo = ObtenerPrecioPorKilo();
            subtotal = CalcularSubtotal();
            cargoUrgente = CalcularCargoUrgente(subtotal);
            total = CalcularTotal(subtotal, cargoUrgente);

            AplicarDescuento(ref total);
        }

        public string CrearResumen()
        {
            double precioPorKilo;
            double subtotal;
            double cargoUrgente;
            double total;

            ObtenerDatosServicio(out precioPorKilo, out subtotal, out cargoUrgente, out total);

            string textoUrgente = "No";

            if (urgente == true)
            {
                textoUrgente = "Sí";
            }

            string resumen = "";

            resumen += "RESUMEN DEL SERVICIO" + Environment.NewLine;
            resumen += "Cliente: " + cliente + Environment.NewLine;
            resumen += "Tipo de servicio: " + tipoServicio + Environment.NewLine;
            resumen += "Kilos: " + kilos.ToString("0.00") + Environment.NewLine;
            resumen += "Precio por kilo: $" + precioPorKilo.ToString("0.00") + Environment.NewLine;
            resumen += "Servicio urgente: " + textoUrgente + Environment.NewLine;
            resumen += "Subtotal: $" + subtotal.ToString("0.00") + Environment.NewLine;
            resumen += "Cargo urgente: $" + cargoUrgente.ToString("0.00") + Environment.NewLine;

            if (kilos >= 10)
            {
                resumen += "Descuento aplicado: 10%" + Environment.NewLine;
            }
            else
            {
                resumen += "Descuento aplicado: No aplica" + Environment.NewLine;
            }

            resumen += "Total a pagar: $" + total.ToString("0.00") + Environment.NewLine;

            return resumen;
        }
    }
}