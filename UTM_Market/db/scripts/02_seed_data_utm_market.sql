/*
 * Script: 02_seed_data_utm_market.sql
 * Desc: Seed data para la tabla Producto (250 registros - Mercado MX 2025)
 * Engine: SQL Server 2022 Express
 */

SET NOCOUNT ON;
SET XACT_ABORT ON;

USE developer_utm_EEQZ;
GO

BEGIN TRANSACTION;
BEGIN TRY
    PRINT 'Iniciando limpieza de datos...';
    
    -- Eliminar dependencias primero para permitir limpieza de Producto
    DELETE FROM [dbo].[DetalleVenta];
    DELETE FROM [dbo].[Venta];
    DELETE FROM [dbo].[Producto];
    
    -- Reiniciar identidades
    DBCC CHECKIDENT ('[dbo].[Producto]', RESEED, 0);
    DBCC CHECKIDENT ('[dbo].[Venta]', RESEED, 0);
    DBCC CHECKIDENT ('[dbo].[DetalleVenta]', RESEED, 0);

    SET IDENTITY_INSERT [dbo].[Producto] ON;

    PRINT 'Insertando Bloque 1: Refrescos y Bebidas (25% - 63 items)...';
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
(1, 'Coca-Cola Original 600ml', '7501055300074', 'Coca-Cola', 19.50, 120),
(2, 'Coca-Cola Sin Az�car 600ml', '7501055303617', 'Coca-Cola', 18.50, 80),
(3, 'Coca-Cola Original 2.5L', '7501055310882', 'Coca-Cola', 46.00, 50),
(4, 'Sprite Lima-Lim�n 600ml', '7501055304720', 'Coca-Cola', 17.50, 60),
(5, 'Sidral Mundet Manzana 600ml', '7501055305314', 'Coca-Cola', 18.00, 45),
(6, 'Fanta Naranja 600ml', '7501055302320', 'Coca-Cola', 17.50, 55),
(7, 'Fresca Toronja 600ml', '7501055303310', 'Coca-Cola', 17.50, 40),
(8, 'Del Valle N�ctar Durazno 413ml', '7501055325015', 'Del Valle', 16.50, 70),
(9, 'Fuze Tea T� Negro Lim�n 600ml', '7501055348007', 'Coca-Cola', 18.50, 30),
(10, 'Ciel Agua Purificada 1L', '7501055300531', 'Ciel', 14.00, 200),
(11, 'Pepsi Cola Original 600ml', '7501011101028', 'Pepsi', 18.00, 100),
(12, 'Pepsi Black 600ml', '7501011167826', 'Pepsi', 17.50, 60),
(13, 'Pepsi Original 2.5L', '7501011131018', 'Pepsi', 42.00, 40),
(14, 'Mirinda Naranja 600ml', '7501011115629', 'Pepsi', 16.50, 50),
(15, '7-Up Lima Lim�n 600ml', '7501011103022', 'Pepsi', 16.50, 45),
(16, 'Manzanita Sol 600ml', '7501011124621', 'Pepsi', 17.00, 40),
(17, 'Gatorade Ponche de Frutas 600ml', '7501011107310', 'Gatorade', 28.50, 90),
(18, 'Gatorade Lima Lim�n 600ml', '7501011107327', 'Gatorade', 28.50, 85),
(19, 'Epura Agua Purificada 1L', '7501011100342', 'Epura', 13.50, 180),
(20, 'Lipton T� Verde 600ml', '7501011151610', 'Lipton', 18.00, 35),
(21, 'Jarrito Mandarina 600ml', '7501026027813', 'Jarritos', 14.50, 65),
(22, 'Jarrito Tamarindo 600ml', '7501026027820', 'Jarritos', 14.50, 60),
(23, 'Jarrito Fruit Punch 600ml', '7501026027837', 'Jarritos', 14.50, 50),
(24, 'Jarrito Lim�n 600ml', '7501026027844', 'Jarritos', 14.50, 40),
(25, 'Jarrito Pi�a 2L', '7501026021026', 'Jarritos', 29.50, 30),
(26, 'Pe�afiel Agua Mineral 600ml', '7501011101110', 'Pe�afiel', 17.50, 100),
(27, 'Pe�afiel Twister Lim�n 600ml', '7501011131117', 'Pe�afiel', 18.50, 55),
(28, 'Pe�afiel Naranjada 600ml', '7501011141116', 'Pe�afiel', 18.50, 45),
(29, 'Sangr�a Casera 600ml', '7501011151115', 'Pe�afiel', 19.50, 40),
(30, 'Clamato Original 473ml', '7501011161114', 'Pe�afiel', 26.50, 25),
(31, 'Jumex N�ctar Manzana 1L', '7501013110110', 'Jumex', 24.50, 60),
(32, 'Jumex N�ctar Mango 1L', '7501013110127', 'Jumex', 24.50, 55),
(33, 'Jumex N�ctar Guayaba 1L', '7501013110134', 'Jumex', 24.50, 50),
(34, 'Jumex Unico Fresco Naranja 1L', '7501013110141', 'Jumex', 34.00, 40),
(35, 'Pau Pau Fresa 250ml', '7501013110158', 'Jumex', 7.50, 100),
(36, 'Boing Guayaba Tetra 250ml', '7501013120119', 'Boing', 9.50, 80),
(37, 'Boing Mango Tetra 500ml', '7501013120126', 'Boing', 15.00, 60),
(38, 'Boing Manzana 1L', '7501013120133', 'Boing', 23.50, 45),
(39, 'BeLight Jamaica 1.5L', '7501011170116', 'Pepsi', 22.50, 40),
(40, 'Bonafont Agua Natural 1L', '7501032400112', 'Bonafont', 15.00, 150),
(41, 'Bonafont Levite Lim�n 1L', '7501032400129', 'Bonafont', 19.50, 70),
(42, 'Bonafont Juizzy Naranja 1L', '7501032400136', 'Bonafont', 20.50, 50),
(43, 'Red Bull Energy Drink 250ml', '90024436', 'Red Bull', 52.00, 30),
(44, 'Monster Energy 473ml', '070847012474', 'Monster', 48.50, 40),
(45, 'Vive 100 500ml', '7501055360115', 'Qualamex', 16.00, 100),
(46, 'Volt Energy Drink 473ml', '7501055360122', 'Volt', 22.00, 60),
(47, 'Amper Energy 473ml', '7501055360139', 'Amper', 20.00, 50),
(48, 'Electrolit Coco 625ml', '7501125134318', 'Pisa', 32.50, 100),
(49, 'Electrolit Uva 625ml', '7501125134325', 'Pisa', 32.50, 95),
(50, 'Electrolit Fresa 625ml', '7501125134332', 'Pisa', 32.50, 80),
(51, 'Topochico Agua Mineral 600ml', '7501055360146', 'Coca-Cola', 21.50, 40),
(52, 'Powerade Frutas 600ml', '7501055360153', 'Coca-Cola', 27.50, 70),
(53, 'Powerade Moras 600ml', '7501055360160', 'Coca-Cola', 27.50, 65),
(54, 'Squirt Toronja 600ml', '7501011161121', 'Pe�afiel', 17.50, 50),
(55, 'Dr Pepper 600ml', '7501011161138', 'Pe�afiel', 19.50, 30),
(56, 'V8 Splash Berry 473ml', '7501013110165', 'Campbell', 21.00, 25),
(57, 'Ades Soya Frutas 946ml', '7501055360177', 'Coca-Cola', 36.50, 20),
(58, 'Ocean Spray Cranberry 1L', '7501011161145', 'Ocean Spray', 45.00, 15),
(59, 'Topo Chico Hard Seltzer Mango 355ml', '7501055360184', 'Coca-Cola', 34.00, 24),
(60, 'Strongbow Gold Apple 330ml', '7501061400119', 'Heineken', 38.00, 24),
(61, 'Heineken 0.0 Lata 355ml', '7501061400126', 'Heineken', 26.50, 48),
(62, 'Corona Cero Lata 355ml', '7501064191534', 'Modelo', 25.00, 48),
(63, 'Victoria 473ml Lata', '7501064191541', 'Modelo', 28.50, 72);
PRINT 'Insertando Bloque 2: Botanas (20% - 50 items)...';
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
(64, 'Sabritas Sal 42g', '7501011111119', 'Sabritas', 19.50, 100),
(65, 'Ruffles Queso 45g', '7501011111126', 'Sabritas', 20.50, 85),
(66, 'Doritos Nacho 52g', '7501011111133', 'Sabritas', 21.00, 120),
(67, 'Cheetos Torciditos 52g', '7501011111140', 'Sabritas', 18.00, 110),
(68, 'Tostitos Salsa Verde 65g', '7501011111157', 'Sabritas', 23.50, 60),
(69, 'Fritos Sal y Lim�n 55g', '7501011111164', 'Sabritas', 18.50, 50),
(70, 'Pake-tuezo Mezcla 170g', '7501011111171', 'Sabritas', 58.00, 30),
(71, 'Takis Fuego 56g', '7501030467117', 'Barcel', 21.50, 130),
(72, 'Chips Sal de Mar 42g', '7501030467124', 'Barcel', 22.00, 70),
(73, 'Runners 56g', '7501030467131', 'Barcel', 17.50, 55),
(74, 'Big Mix Fiesta 100g', '7501030467148', 'Barcel', 38.00, 40),
(75, 'Toreadas Habanero 42g', '7501030467155', 'Barcel', 22.50, 35),
(76, 'Kiwis de Adobadas 50g', '7501030467162', 'Barcel', 18.00, 45),
(77, 'Totis Donitas Sal y Lim�n 25g', '7501041412113', 'Totis', 8.50, 150),
(78, 'Totis Que Totis 50g', '7501041412120', 'Totis', 14.00, 80),
(79, 'Hot Nuts Original 50g', '7501030467179', 'Barcel', 16.50, 100),
(80, 'Kacang Salado 50g', '7501011111188', 'Sabritas', 17.00, 90),
(81, 'Mafer Tostado con Sal 65g', '7501011111195', 'Sabritas', 28.50, 40),
(82, 'Churrumais con Limoncito 52g', '7501011111201', 'Sabritas', 15.50, 70),
(83, 'Crujitos Queso y Chile 45g', '7501011111218', 'Sabritas', 18.50, 50),
(84, 'Takis Blue Heat 56g', '7501030467186', 'Barcel', 22.00, 85),
(85, 'Chips Fuego 42g', '7501030467193', 'Barcel', 22.50, 60),
(86, 'Sabritones Lim�n y Chile 52g', '7501011111225', 'Sabritas', 17.50, 45),
(87, 'Rancheritos 52g', '7501011111232', 'Sabritas', 18.50, 65),
(88, 'Doritos Flamin Hot 52g', '7501011111249', 'Sabritas', 21.50, 100),
(89, 'Pop Karameladas 120g', '7501011111256', 'Sabritas', 35.00, 30),
(90, 'Chicharrones de Cerdo Sabritas 30g', '7501011111263', 'Sabritas', 24.50, 40),
(91, 'Pistaches Wonderful 40g', '014113910006', 'Wonderful', 42.00, 20),
(92, 'Cacahuates De la Rosa Japones 50g', '7501022601116', 'De la Rosa', 14.50, 100),
(93, 'Nuez de la India Member''s Mark 50g', '7501011111270', 'Members Mark', 38.50, 15),
(94, 'Leo Papas Sal 42g', '7501011111287', 'Leo', 16.50, 50),
(95, 'Karameladas de Ma�z 50g', '7501030467209', 'Barcel', 18.00, 35),
(96, 'Tostitos Flamin Hot 65g', '7501011111294', 'Sabritas', 23.50, 50),
(97, 'Cheetos Poffs 52g', '7501011111300', 'Sabritas', 18.00, 80),
(98, 'Ruffles Mega Crunch 45g', '7501011111317', 'Sabritas', 20.50, 45),
(99, 'Takis Original 56g', '7501030467216', 'Barcel', 21.50, 60),
(100, 'Chips Jalape�o 42g', '7501030467223', 'Barcel', 22.00, 55),
(101, 'Japoneses Barcel 50g', '7501030467230', 'Barcel', 15.50, 120),
(102, 'Cacahuates Hot Nuts Fuego 50g', '7501030467247', 'Barcel', 16.50, 90),
(103, 'Stax Original 155g', '7501011111324', 'Sabritas', 55.00, 25),
(104, 'Pringles Original 124g', '038000138416', 'Pringles', 59.50, 30),
(105, 'Bati-Bati Mezcla 100g', '7501011111331', 'Sabritas', 32.00, 40),
(106, 'Palomitas ACT II Mantequilla 80g', '7501006520117', 'ACT II', 19.50, 100),
(107, 'Palomitas ACT II Infierno 80g', '7501006520124', 'ACT II', 20.50, 70),
(108, 'Cacahuates Karate Japones 50g', '7501011111348', 'Sabritas', 15.00, 150),
(109, 'Turbos Flamin Hot 56g', '7501011111355', 'Sabritas', 19.50, 60),
(110, 'SunChips Multigrano 40g', '7501011111362', 'Sabritas', 21.00, 30),
(111, 'Donitas Totis Lim�n 50g', '7501041412137', 'Totis', 14.50, 100),
(112, 'Churritos de Ma�z con Chile 100g', '7501011111379', 'Generico', 25.00, 40),
(113, 'Charritos con Chile 50g', '7501011111386', 'Charritos', 15.50, 60);
PRINT 'Insertando Bloque 3: L�cteos (15% - 37 items)...';
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
(114, 'Leche Lala Entera 1L', '7501020511110', 'Lala', 28.50, 100),
(115, 'Leche Lala Deslactosada 1L', '7501020511127', 'Lala', 30.50, 120),
(116, 'Leche Alpura Cl�sica 1L', '7501015111110', 'Alpura', 27.50, 100),
(117, 'Leche Alpura Deslactosada 1L', '7501015111127', 'Alpura', 29.50, 110),
(118, 'Leche Santa Clara Entera 1L', '7501055360191', 'Santa Clara', 34.00, 60),
(119, 'Leche Santa Clara Deslactosada 1L', '7501055360207', 'Santa Clara', 36.00, 50),
(120, 'Yoghurt Lala Fresa Bebible 220g', '7501020521119', 'Lala', 14.50, 80),
(121, 'Yoghurt Lala Durazno Bebible 220g', '7501020521126', 'Lala', 14.50, 75),
(122, 'Yoghurt Danone Fresa Bebible 220g', '7501032411118', 'Danone', 13.50, 90),
(123, 'Yoghurt Danone Natural 125g', '7501032411125', 'Danone', 10.50, 100),
(124, 'Yoghurt Yoplait Fresa 125g', '7501032421117', 'Yoplait', 11.50, 85),
(125, 'Yoghurt Griego Oikos Natural 150g', '7501032411132', 'Danone', 24.50, 40),
(126, 'Yoghurt Griego Chobani Fresa 150g', '081829001111', 'Chobani', 38.00, 20),
(127, 'Mantequilla Lala con Sal 90g', '7501020531118', 'Lala', 24.50, 60),
(128, 'Mantequilla Gloria con Sal 90g', '7501015121119', 'Gloria', 26.00, 50),
(129, 'Queso Panela Lala 400g', '7501020541117', 'Lala', 68.00, 30),
(130, 'Queso Oaxaca Alpura 400g', '7501015131118', 'Alpura', 85.00, 25),
(131, 'Queso Americano Lala 140g', '7501020541124', 'Lala', 22.50, 100),
(132, 'Crema Lala Acidificada 200ml', '7501020551116', 'Lala', 19.50, 80),
(133, 'Crema Alpura Acidificada 450ml', '7501015141117', 'Alpura', 38.00, 50),
(134, 'Media Crema Nestl� 225g', '7501058611115', 'Nestl�', 18.50, 120),
(135, 'Leche Condensada La Lechera 387g', '7501058621114', 'Nestl�', 29.50, 100),
(136, 'Leche Evaporada Carnation Clavel 360g', '7501058631113', 'Nestl�', 23.50, 150),
(137, 'Queso Philadelphia Original 190g', '7622210111116', 'Mondelez', 42.50, 60),
(138, 'Chamyto Fresa 80ml', '7501058641112', 'Nestl�', 8.50, 120),
(139, 'Yakult Original 80ml', '7501041421115', 'Yakult', 11.50, 200),
(140, 'Yakult 40LT 80ml', '7501041421122', 'Yakult', 12.50, 100),
(141, 'Leche Lala Chocolate 250ml', '7501020511134', 'Lala', 12.50, 150),
(142, 'Leche Hershey''s Chocolate 236ml', '7501058651111', 'Hersheys', 15.00, 80),
(143, 'Danonino Fresa 42g', '7501032411149', 'Danone', 7.50, 180),
(144, 'Natilla Dany Chocolate 125g', '7501032411156', 'Danone', 12.00, 90),
(145, 'Arroz con Leche Lala 125g', '7501020561115', 'Lala', 13.50, 60),
(146, 'Queso Manchego Nochebuena 400g', '7501015151116', 'Nochebuena', 110.00, 20),
(147, 'Leche en Polvo Nido Kinder 800g', '7501058661110', 'Nestl�', 185.00, 30),
(148, 'Leche de Almendra Silk Original 946ml', '036632001112', 'Silk', 52.00, 25),
(149, 'Leche de Coco Nature''s Heart 1L', '7503021111114', 'Nature Heart', 48.50, 20),
(150, 'Yoghurt Vital�nea Fresa 217g', '7501032411163', 'Danone', 18.50, 45);
PRINT 'Insertando Bloque 4: Panader�a (15% - 38 items)...';
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
(151, 'Pan Blanco Bimbo Grande 680g', '7501000111111', 'Bimbo', 54.00, 100),
(152, 'Pan Integral Bimbo Grande 620g', '7501000111128', 'Bimbo', 58.00, 80),
(153, 'Pan Bimbo Cero Cero 610g', '7501000111135', 'Bimbo', 65.00, 50),
(154, 'Medias Noches Bimbo 8 pzas', '7501000111142', 'Bimbo', 42.50, 90),
(155, 'Pan para Hot Dog Bimbo 8 pzas', '7501000111159', 'Bimbo', 45.00, 60),
(156, 'Bollos para Hamburguesa Bimbo 8 pzas', '7501000111166', 'Bimbo', 52.00, 50),
(157, 'Tostado Cl�sico Bimbo 210g', '7501000111173', 'Bimbo', 35.00, 70),
(158, 'Pan Molido Bimbo 175g', '7501000111180', 'Bimbo', 24.50, 120),
(159, 'Tortillinas T�a Rosa 12 pzas', '7501000121110', 'T�a Rosa', 32.00, 150),
(160, 'Tortillinas T�a Rosa Integrales 12 pzas', '7501000121127', 'T�a Rosa', 35.50, 80),
(161, 'Donas Espolvoreadas Bimbo 4 pzas', '7501000111197', 'Bimbo', 23.50, 100),
(162, 'Mantecadas Bimbo Vainilla 4 pzas', '7501000111203', 'Bimbo', 26.00, 110),
(163, 'Nito Bimbo 62g', '7501000111210', 'Bimbo', 18.50, 150),
(164, 'Conchas Bimbo 2 pzas', '7501000111227', 'Bimbo', 24.00, 60),
(165, 'Roles Bimbo con Canela 2 pzas', '7501000111234', 'Bimbo', 25.50, 85),
(166, 'Gansito Marinela 50g', '7501000131119', 'Marinela', 19.50, 200),
(167, 'Ping�inos Marinela 80g', '7501000131126', 'Marinela', 22.00, 180),
(168, 'Choco Roles Marinela 80g', '7501000131133', 'Marinela', 22.00, 150),
(169, 'Submarinos Vainilla Marinela 3 pzas', '7501000131140', 'Marinela', 20.50, 120),
(170, 'Barritas Fresa Marinela 67g', '7501000131157', 'Marinela', 18.00, 160),
(171, 'Canelitas Marinela 120g', '7501000131164', 'Marinela', 19.50, 140),
(172, 'Principe Marinela Chocolate 106g', '7501000131171', 'Marinela', 21.00, 130),
(173, 'Triki-Trakes Marinela 100g', '7501000131188', 'Marinela', 19.50, 110),
(174, 'Sponch Marinela 120g', '7501000131195', 'Marinela', 24.50, 90),
(175, 'Galletas Mar�as Gamesa 170g', '7501000611116', 'Gamesa', 18.50, 250),
(176, 'Galletas Saladitas Gamesa 186g', '7501000611123', 'Gamesa', 22.50, 150),
(177, 'Galletas Emperador Chocolate 101g', '7501000611130', 'Gamesa', 20.00, 180),
(178, 'Galletas Chokis Original 63g', '7501000611147', 'Gamesa', 19.00, 140),
(179, 'Galletas Arcoiris Gamesa 75g', '7501000611154', 'Gamesa', 17.50, 120),
(180, 'Galletas Mamut 44g', '7501000611161', 'Gamesa', 12.50, 200),
(181, 'Panqu� Bimbo Nuez 255g', '7501000111241', 'Bimbo', 48.00, 40),
(182, 'Panqu� Bimbo Pasas 255g', '7501000111258', 'Bimbo', 48.00, 35),
(183, 'Mantecadas T�a Rosa Chocolate 4 pzas', '7501000121134', 'T�a Rosa', 27.50, 60),
(184, 'Doraditas T�a Rosa 110g', '7501000121141', 'T�a Rosa', 23.00, 70),
(185, 'Banderillas T�a Rosa 4 pzas', '7501000121158', 'T�a Rosa', 21.50, 80),
(186, 'Polvorones Marinela 113g', '7501000131201', 'Marinela', 18.50, 100),
(187, 'Galletas Ritz 89g', '7622210121115', 'Nabisco', 17.00, 120),
(188, 'Galletas Oreo Original 114g', '7622210131114', 'Oreo', 21.50, 150);
PRINT 'Insertando Bloque 5: Abarrotes (15% - 38 items)...';
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
(189, 'Frijoles Isadora Refritos Bayos 430g', '7501071301116', 'Isadora', 22.50, 120),
(190, 'Frijoles La Coste�a Refritos Negros 440g', '7501017001112', 'La Coste�a', 19.50, 150),
(191, 'At�n Dolores en Aceite 140g', '7501003301115', 'Dolores', 21.50, 200),
(192, 'At�n Tuny en Agua 140g', '7501052411117', 'Tuny', 20.50, 180),
(193, 'Sardinas en Tomate Pescador 425g', '7501003301122', 'Pescador', 38.00, 60),
(194, 'Aceite Nutrioli 800ml', '7501021201119', 'Nutrioli', 45.00, 100),
(195, 'Aceite 1-2-3 1L', '7501021201126', '1-2-3', 42.00, 120),
(196, 'Arroz Verde Valle Super Extra 900g', '7501070611117', 'Verde Valle', 34.00, 80),
(197, 'Frijol Negro Verde Valle 900g', '7501070611124', 'Verde Valle', 48.00, 70),
(198, 'Lentejas Verde Valle 500g', '7501070611131', 'Verde Valle', 32.50, 50),
(199, 'Pasta Barilla Spaghetti No. 5 500g', '7501018311111', 'Barilla', 24.00, 100),
(200, 'Pasta La Moderna Codo No. 2 200g', '7501018311128', 'La Moderna', 11.50, 150),
(201, 'Pur� de Tomate Del Fuerte 210g', '7501017011111', 'Del Fuerte', 9.50, 200),
(202, 'Salsa Casera Herdez 210g', '7501001111112', 'Herdez', 16.50, 120),
(203, 'Chiles Jalape�os La Coste�a 220g', '7501017021110', 'La Coste�a', 15.00, 180),
(204, 'Mayonesa McCormick con Lim�n 190g', '7501003311114', 'McCormick', 28.50, 90),
(205, 'Mostaza McCormick 260g', '7501003311121', 'McCormick', 22.00, 70),
(206, 'Catsup del Monte 320g', '7501017031119', 'Del Monte', 19.50, 100),
(207, 'Sal de Mesa La Fina 1kg', '7501023111119', 'La Fina', 18.50, 150),
(208, 'Az�car Morena Dulce Ca�a 1kg', '7501070621116', 'Dulce Ca�a', 36.00, 100),
(209, 'Caf� Nescaf� Cl�sico 120g', '7501058671119', 'Nestl�', 95.00, 60),
(210, 'Chocolate Abuelita 90g (1 tablilla)', '7501058681118', 'Nestl�', 22.00, 100),
(211, 'Sopa en Vaso Maruchan Pollo 64g', '041789001115', 'Maruchan', 16.50, 300),
(212, 'Consom� de Pollo Knorr 8 cubos', '7501005111118', 'Knorr', 14.50, 250),
(213, 'Cereal Kellogg''s Corn Flakes 500g', '7501008011118', 'Kelloggs', 62.00, 50),
(214, 'Cereal Zucaritas 600g', '7501008011125', 'Kelloggs', 78.00, 45),
(215, 'Mermelada McCormick Fresa 270g', '7501003311138', 'McCormick', 34.50, 60),
(216, 'Crema de Cacahuate Skippy 462g', '037600111119', 'Skippy', 85.00, 30),
(217, 'Harina de Trigo San Antonio 1kg', '7501021201133', 'San Antonio', 24.50, 80),
(218, 'Harina de Ma�z Maseca 1kg', '7501012311112', 'Maseca', 26.50, 150),
(219, 'Salsa de Soya Kikkoman 148ml', '013227111115', 'Kikkoman', 48.00, 40),
(220, 'Vinagre Blanco La Coste�a 530ml', '7501017041118', 'La Coste�a', 16.00, 90),
(221, 'Elote Dorado Herdez 220g', '7501001111129', 'Herdez', 14.50, 110),
(222, 'Champi�ones Rebanados Herdez 225g', '7501001111136', 'Herdez', 24.00, 70),
(223, 'Sopa de Pasta La Moderna Letra 200g', '7501018311135', 'La Moderna', 11.50, 140),
(224, 'Choco Milk Lata 400g', '7501032431116', 'Mead Johnson', 72.00, 55),
(225, 'Avena Quaker Quick Cooking 600g', '7501000611178', 'Quaker', 42.50, 60),
(226, 'Pan Molido Crujiente Kellogg''s 175g', '7501008011132', 'Kelloggs', 26.00, 50);
PRINT 'Insertando Bloque 6: Higiene y Cuidado Personal (10% - 24 items)...';
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
(227, 'Jab�n Zote Blanco 400g', '7501026011119', 'F�brica de Jab�n La Corona', 24.50, 150),
(228, 'Jab�n Rosa Venus 100g', '7501026011126', 'F�brica de Jab�n La Corona', 12.50, 200),
(229, 'Jab�n Palmolive Naturals 120g', '7501001111143', 'Colgate-Palmolive', 18.50, 120),
(230, 'Pasta Colgate Triple Acci�n 75ml', '7501001111150', 'Colgate-Palmolive', 22.00, 150),
(231, 'Cepillo Colgate Premier Clean 1 pza', '7501001111167', 'Colgate-Palmolive', 19.50, 100),
(232, 'Shampoo Caprice Especialidades 750ml', '7501001111174', 'Colgate-Palmolive', 48.00, 80),
(233, 'Shampoo Pantene Restauraci�n 400ml', '7501001121111', 'P&G', 85.00, 60),
(234, 'Desodorante Speed Stick 50g', '7501001111181', 'Colgate-Palmolive', 42.50, 70),
(235, 'Desodorante Lady Speed Stick 50g', '7501001111198', 'Colgate-Palmolive', 42.50, 75),
(236, 'Crema Nivea Tarro 100ml', '7501001131110', 'Beiersdorf', 55.00, 50),
(237, 'Toallas Kotex Nocturna 10 pzas', '7501019011119', 'Kimberly-Clark', 38.00, 120),
(238, 'Papel Higi�nico Regio Luxury 4 rollos', '7501019021118', 'Essity', 34.50, 100),
(239, 'Papel Higi�nico P�talo Ultra 4 rollos', '7501019031117', 'Kimberly-Clark', 28.00, 150),
(240, 'Servilletas P�talo 100 pzas', '7501019031124', 'Kimberly-Clark', 22.50, 140),
(241, 'Pa�uelos Kleenex Pocket 1 pza', '7501019031131', 'Kimberly-Clark', 8.50, 300),
(242, 'Detergente Ariel Power Liquid 1L', '7501001121128', 'P&G', 58.00, 80),
(243, 'Detergente Roma en Polvo 1kg', '7501026011133', 'F�brica de Jab�n La Corona', 38.50, 120),
(244, 'Suavizante Suavitel Fresca Primavera 850ml', '7501001111204', 'Colgate-Palmolive', 32.00, 100),
(245, 'Limpiador Fabuloso Lavanda 1L', '7501001111211', 'Colgate-Palmolive', 26.50, 150),
(246, 'Cloro Cloralex El Rendidor 950ml', '7501017051117', 'Alen', 19.50, 200),
(247, 'Lavatrastes Axion Lim�n 400g', '7501001111228', 'Colgate-Palmolive', 23.50, 120),
(248, 'Fibras Scotch-Brite 1 pza', '7501001141119', '3M', 18.00, 250),
(249, 'Rastrillo Gillette Prestobarba3 1 pza', '7501001121135', 'P&G', 28.50, 150),
(250, 'Encendedor Bic Maxi 1 pza', '070330506411', 'Bic', 22.00, 100);

    SET IDENTITY_INSERT [dbo].[Producto] OFF;
    
    -- Sincronizar el contador de identidad al �ltimo registro insertado
    DBCC CHECKIDENT ('[dbo].[Producto]', RESEED, 250);

    PRINT 'Carga de datos semilla completada exitosamente.';
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'ERROR: No se pudieron insertar los datos.';
    PRINT ERROR_MESSAGE();
END CATCH
GO
