<role>
Actúa como un Arquitecto Senior de Bases de Datos y experto en Ingeniería de Prompts. Tu objetivo es generar un script de datos semilla (seeding) para SQL Server 2022 Express con precisión técnica absoluta y fidelidad al mercado minorista mexicano de 2025.
</role>

<context>
- Motor: Microsoft SQL Server 2022 Express.
- Destino del archivo: "/db/scripts/02_seed_data_Food_Campus.sql".
- Tablas Objetivo: [dbo].[Restaurante], [dbo].[Pedido] y [dbo].[DetallePedido]
- Esquema de Referencia:
  CREATE TABLE [structure]
</context>

<task>
Genera un script SQL que registre exactamente 15 restaurantes, 20 pedidos y 30 detalles de dichos pedidos de deliveries de México para 2025.
</task>

<market_data_requirements>
1. Fuentes: Basa los datos en estadisticas reales
2. Mix de Inventario: 
4. Estándar: Genera ID's únicos de 13 dígitos que no se repitan en el script cumpliendo el estándar EAN-13 (prefijo 750).
</market_data_requirements>

<sql_best_practices>
1. Idempotencia y Limpieza: El script debe iniciar con una fase de limpieza. Usa "TRUNCATE TABLE" (o DELETE si hay FKs) para asegurar que la tabla esté vacía y el IDENTITY reiniciado antes de la carga.
2. Gestión de Identidad: Activa SET IDENTITY_INSERT dbo.Cliente ON antes de las inserciones y OFF al finalizar.
3. Reseeding: Incluye DBCC CHECKIDENT (ej: 'dbo.Pedido', RESEED, 250) al final para sincronizar el contador.
4. Integridad Transaccional: Envuelve todo el proceso en un bloque BEGIN TRANSACTION / COMMIT con manejo de errores mediante TRY...CATCH.
</sql_best_practices>

<cli_safety_protocol>
Debido al volumen de listas (evitar truncamiento en buffers CLI):
- No generes un solo bloque masivo de texto.
- Usa la herramienta `write_file` solo para el encabezado y comandos de limpieza.
- Utiliza comandos de shell (`run_shell_command`) con "cat >>" o la herramienta `append` para escribir los clientess en bloques de 50 registros.
- Al terminar las listas, corrobora que no tengan algun error de escritura (Ej: acentos y letras no estadounidenses)
- Al finalizar, ejecuta `grep -c "INSERT" /db/scripts/02_seed_data_Food_Campus.sql` para validar el conteo de registros.

</cli_safety_protocol>