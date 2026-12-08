# Uso-de-clases-y-objetos

Descripción del programa

El programa consiste en un sistema de gestión de productos para una tienda escolar, desarrollado en C#. Permite registrar productos, consultar sus informaciones, realizar ventas y reabastecer las existencias. Utiliza una clase llamada Producto, objetos, constructor y encapsulamiento para proteger los datos y evitar registros u operaciones inválidas.

 Entrada de datos

El usuario deberá introducir los siguientes datos:

- Código del producto.
- Nombre del producto.
- Precio del producto.
- Cantidad existente.

También ingresará las opciones del menú para realizar las siguientes operaciones:

- Seleccionar un producto.
- Indicar la cantidad que desea vender.
- Indicar la cantidad que desea reabastecer.

 Procesamiento

El programa recibe y valida los datos introducidos por el usuario. Crea tres objetos de la clase Producto mediante el constructor y aplica las reglas establecidas para proteger la información.

Permite realizar las siguientes operaciones:

- Registrar: crea los productos con sus respectivos datos.
- Validar: comprueba que el nombre no esté vacío, el precio sea mayor que cero y la existencia no sea negativa.
- Vender: resta de la existencia la cantidad vendida, siempre que haya suficientes unidades disponibles.
- Reabastecer: aumenta la existencia según la cantidad ingresada.
- Mostrar información: presenta los datos de cada producto registrado.

Salida

El programa muestra en pantalla:

- La información de los tres productos registrados.
- Mensajes de confirmación cuando una venta o un reabastecimiento se realizan correctamente.
- Mensajes cuando se introducen datos inválidos o se intenta vender una cantidad superior a la existencia.
- Las existencias actualizadas después de cada operación.

  Pruebas

  precio negativo
  <img width="469" height="181" alt="WhatsApp Image 2026-12-07 at 9 10 50 PM" src="https://github.com/user-attachments/assets/5b0a15e1-687d-4a5a-bfa9-61d1dc9c0909" />

  nombre vacio
  <img width="460" height="141" alt="WhatsApp Image 2026-12-07 at 9 14 54 PM" src="https://github.com/user-attachments/assets/7ce7193e-9f9e-4112-b3f5-39e0b9f1140a" />

venta mayor que la existencia
<img width="467" height="149" alt="WhatsApp Image 2026-12-07 at 9 14 18 PM" src="https://github.com/user-attachments/assets/e69f25e4-3529-4e4b-a234-985982a920d6" />

