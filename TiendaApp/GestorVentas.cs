namespace TiendaApp;
/// <summary>
/// havemos la gestion de los descuentos y precios de las ventas 
/// </summary>
public class GestorVentas 
{
    /// <summary>
    /// asignaremos 1 para los clientes estandar y 2 para los clientes vip
    /// los clientes vip gozaran de privilegios
    /// </summary>
    public int TipoCliente { get; set; }
    /// <summary>
    /// aplicaremos la antiguedad en los clientes vip, para que recivan un descuento de 5 euros
    /// </summary>
    public int Antiguedad { get; set; }
        
/// <summary>
/// pasaremos los valores de precio y cantidad para hacer los distintos calculos y descuentos segun su rango
/// </summary>
/// <param name="precio">el precio se pasara en euros ya que la tienda esta en europa</param>
/// <param name="cantidad">la cantidad sera por unidades</param>
/// <returns>devolvemos el precio con los descuentos aplicados</returns>
/// <exception cref="Exception">lanza la excepcion si el precio o la cantidad es menor o igual a 0</exception>
    public decimal CalcularTotal(decimal precio, int cantidad)
    {
        const decimal DESCUENTO_ESTANDAR = 0.90m;
        const decimal DESCUENTO_VIP = 0.80m;
        const decimal DESCUENTO_ANTIGUEDAD= 5m;
        
        if (precio <= 0 || cantidad <= 0)throw new Exception("Error");
        
        var resultado = precio * cantidad;
        
        switch (TipoCliente)
        {
            case 1:
                resultado *= DESCUENTO_ESTANDAR;
                break;
            case 2:
            {
                resultado *= DESCUENTO_VIP;
                if (Antiguedad > 5) 
                    resultado -= DESCUENTO_ANTIGUEDAD;
                break;
            }
        }

        return resultado;
    }
/// <summary>
/// este metodo esta creado para liberar el metodo de ImprimirFactura de tanto trabajo
/// </summary>
    public void ImprimirCabecera()
    {
        Console.WriteLine("***************************");
        Console.WriteLine("**** FACTURA DE COMPRA ****");
        Console.WriteLine("***************************");
    }

/// <summary>
/// imprimimos la factura, llamando al metodo ImprimirCabecera y guardando el resultado en total que nos devuelve el metodo CalcularTotal
/// </summary>
/// <param name="precio">se pondar en euros</param>
/// <param name="cantidad">la cantidad sera en unidades</param>
    public void ImprimirFactura(decimal precio, int cantidad)
    {
        ImprimirCabecera();
        decimal total = CalcularTotal(precio, cantidad);
        Console.WriteLine("Total a pagar: " + total + " EUR");
        Console.WriteLine("Gracias por su visita..");
    }
}