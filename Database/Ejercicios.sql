-- Ejercicio 1 - Obtener todos los clientes que viven en "Ciudad de México"
SELECT nombre, email
FROM clientes
WHERE ciudad = 'Ciudad de México';

-- Ejercicio 2 - Listar todos los productos con un precio mayor a $500, ordenados de manera descendente
SELECT nombre, categoria, precio, stock
FROM productos
WHERE precio > 500 
ORDER BY precio DESC;

-- Ejercicio 3 - Mostrar el nombre y correo electrónico de todos los clientes registrados en 2024
SELECT nombre, email
FROM clientes
WHERE YEAR(fecha_registro) = 2024;

-- Ejercicio 4 - Contar cuantos productos hay por cada categoría
SELECT categoria, COUNT(*) AS total_productos
FROM productos
GROUP BY categoria;

-- Ejercicio 5 - Buscar el producto más vendido y obtener su nombre y la cantidad total vendida
SELECT TOP 1 p.nombre, SUM(dp.cantidad) AS total_vendida
FROM detalle_pedidos dp
JOIN productos p ON p.id = dp.id_producto
GROUP BY p.id, p.nombre
ORDER BY total_vendida DESC;

-- Ejercicio 6 - Calcular el total de ventas por cada cliente y mostrar su nombre y el total gastado
SELECT c.nombre, SUM(dp.cantidad * dp.precio_unitario) AS total_gastado
FROM pedidos pd
JOIN clientes c ON c.id = pd.id_cliente
JOIN detalle_pedidos dp ON dp.id_pedido = pd.id
GROUP BY c.id, c.nombre
ORDER BY total_gastado DESC;

-- Ejercicio 7 - Mostrar todos los pedidos con el nombre del cliente y la fecha del pedido
SELECT pd.id, c.nombre, pd.fecha_pedido
FROM pedidos pd
JOIN clientes c ON c.id = pd.id_cliente
ORDER BY pd.fecha_pedido DESC;

