USE DBAutosVendidos;
GO

-- 1. Ventas de Renault en julio de 2026 hechas por Andrés.
-- INNER JOIN + filtros. Esperado: Duster, venta 1004.
SELECT ve.VentaId, ve.Fecha, m.Nombre AS Marca,
       vh.Modelo, vd.Nombre AS Vendedor, ve.PrecioVenta
FROM Ventas AS ve
JOIN Vehiculos AS vh ON vh.VehiculoId = ve.VehiculoId
JOIN Marcas AS m ON m.MarcaId = vh.MarcaId
JOIN Vendedores AS vd ON vd.VendedorId = ve.VendedorId
WHERE ve.Fecha >= '20260701' AND ve.Fecha < '20260801'
  AND m.Nombre = N'Renault'
  AND vd.Nombre = N'Andrés'
ORDER BY ve.Fecha, ve.VentaId;

-- 2. Reporte de julio: incluir vendedores sin ventas.
-- Esperado: Camila (1, 116M), Andrés (1, 79M), Valentina (0, 0).
SELECT vd.Nombre,
       COUNT(ve.VentaId) AS CantidadVentas,
       COALESCE(SUM(ve.PrecioVenta), 0) AS TotalVendido
FROM Vendedores AS vd
LEFT JOIN Ventas AS ve
    ON ve.VendedorId = vd.VendedorId
   AND ve.Fecha >= '20260701' AND ve.Fecha < '20260801'
GROUP BY vd.VendedorId, vd.Nombre
ORDER BY TotalVendido DESC, vd.VendedorId;

-- 3. Clientes con dos o más compras.
-- HAVING filtra después de agrupar. Esperado: Ana López, 2 compras, 166M.
SELECT c.Nombre, COUNT(*) AS Compras, SUM(ve.PrecioVenta) AS TotalComprado
FROM Clientes AS c
JOIN Ventas AS ve ON ve.ClienteId = c.ClienteId
GROUP BY c.ClienteId, c.Nombre
HAVING COUNT(*) >= 2
ORDER BY TotalComprado DESC, c.ClienteId;

-- 4. Unidades que aún no se han vendido.
-- Compara por VehiculoId, no por modelo. Esperado: 103, 105, 108 y 109.
SELECT vh.VehiculoId, m.Nombre AS Marca, vh.Modelo, vh.PrecioLista
FROM Vehiculos AS vh
JOIN Marcas AS m ON m.MarcaId = vh.MarcaId
WHERE NOT EXISTS (
    SELECT 1
    FROM Ventas AS ve
    WHERE ve.VehiculoId = vh.VehiculoId
)
ORDER BY vh.VehiculoId;

-- 5. Las dos ventas de mayor valor.
-- En SQL Server es TOP, no LIMIT. Esperado: 1003, 1002.
SELECT TOP (2) VentaId, Fecha, PrecioVenta
FROM Ventas
ORDER BY PrecioVenta DESC, VentaId;

-- 6. Marcas sin vehículos registrados.
-- Esperado: Nissan. No es lo mismo que "marcas sin ventas".
SELECT m.MarcaId, m.Nombre
FROM Marcas AS m
LEFT JOIN Vehiculos AS vh ON vh.MarcaId = m.MarcaId
WHERE vh.VehiculoId IS NULL;

-- 7. Diferencia entre precio de lista y precio real de cada venta.
-- Columna calculada. Para la venta 1003, la diferencia es 3M.
SELECT ve.VentaId, vh.Modelo, vh.PrecioLista, ve.PrecioVenta,
       vh.PrecioLista - ve.PrecioVenta AS Diferencia
FROM Ventas AS ve
JOIN Vehiculos AS vh ON vh.VehiculoId = ve.VehiculoId
ORDER BY Diferencia DESC, ve.VentaId;

-- 8. Última venta de cada vendedor que haya vendido.
-- Extra: ROW_NUMBER reinicia la numeración por vendedor.
-- Esperado: Camila 1005, Andrés 1004.
;WITH VentasOrdenadas AS (
    SELECT VentaId, VendedorId, Fecha, PrecioVenta,
           ROW_NUMBER() OVER (
               PARTITION BY VendedorId
               ORDER BY Fecha DESC, VentaId DESC
           ) AS Fila
    FROM Ventas
)
SELECT vd.Nombre, ve.VentaId, ve.Fecha, ve.PrecioVenta
FROM VentasOrdenadas AS ve
JOIN Vendedores AS vd ON vd.VendedorId = ve.VendedorId
WHERE ve.Fila = 1
ORDER BY vd.VendedorId;
