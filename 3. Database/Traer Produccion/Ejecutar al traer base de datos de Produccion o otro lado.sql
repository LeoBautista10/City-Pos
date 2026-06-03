

if exists (select  *from Tb_Cat_ConfigPacs
where PACId=2 )
	update Tb_Cat_ConfigPacs
		set UserName='lZwtMINCM0VbqWpTDpuV5xeWW5LULVHOMamItp11itI='
		, Password='WQ5xqmJCkvpZ6JJOkAVwgDM7tr10aDjA'
	where PACId=2
else
	INSERT [dbo].[Tb_Cat_ConfigPacs] ( [Cat_CompanyId_FK], [PACId], [UserName], [Password], [Active], [Description], [Created_User], [Created_Date], [Modified_User], [Modified_Date]) VALUES (1, 2, N'lZwtMINCM0VbqWpTDpuV5xeWW5LULVHOMamItp11itI=', N'WQ5xqmJCkvpZ6JJOkAVwgDM7tr10aDjA', 1, NULL, 1, CAST(N'2023-03-28T21:45:15.560' AS DateTime), 1, CAST(N'2023-03-29T11:15:37.850' AS DateTime))
GO

	if exists 
	(select  *from Tb_Cat_ConfigPacs where PACId=1 )
		update Tb_Cat_ConfigPacs
			set UserName='u/HUrnGSH+TD3Eo58JE+Fg=='
			, Password='teARk1AXx34='
		where PACId=1
	else
		INSERT [dbo].[Tb_Cat_ConfigPacs] ( [Cat_CompanyId_FK], [PACId], [UserName], [Password], [Active], [Description], [Created_User], [Created_Date], [Modified_User], [Modified_Date]) VALUES ( 1, 1, N'u/HUrnGSH+TD3Eo58JE+Fg==', N'teARk1AXx34=', 1, NULL, 1, CAST(N'2023-03-29T11:15:08.283' AS DateTime), NULL, NULL)
	GO

-------------- Para facturas de prueba --------------
UPDATE Tb_Cat_Company
SET
	PasswordSAT='12345678a'
	,UserNamePac='TEST010101ST1'
	,UserPasswordPac='123456'
	,FileName_Cer='CSD01_AAA010101AAA.cer'
	,FileName_Key='CSD01_AAA010101AAA.key'
GO
-------------- Para deshabilitar enviar correos --------------
UPDATE Tb_Admin_Parameter
SET
	[Value] = 'xxxxx'
WHERE Category = 'Notification'
	AND [Name] = 'MailNotificationUser'
GO

-------------- UPDATE Contraseña USUARIOS --------------
UPDATE Tb_Admin_User
SET
	PasswordHash = 'AHcLZA9Mjvw5QyOV32oqSRSry+tZrLmVarTXLt1KwMlj/xAYbxHxWniUf7YZo+38ug=='
	,SecurityStamp = '23cb94ae-4533-4b02-bca2-5e4a06562dd3'
GO
-------------- UPDATE correos USUARIOS --------------
UPDATE Tb_Admin_User
SET
	Email = '@itns.com.mx'
GO
-------------- UPDATE correos PROVEEDOR --------------
UPDATE Tb_Cat_Provider
SET
	Email = '@itns.com.mx'

GO
-------------- UPDATE correos CLIENTES --------------
UPDATE Tb_Cat_Customer
SET
	Email = '@itns.com.mx'
GO
-------------- UPDATE Para desabilitar Telefono y Email de los clientes para evitar operaciones en ambientes no productivos Cliente --------------
UPDATE Tb_Cre_Cliente 
SET 
	Telefono = '*' +Telefono , Email =  '*' + Email  
GO
-------------- UPDATE Para desabilitar IMEI1 para evitar operaciones con los dispositivos en ambientes no productivos Dispositivo --------------
UPDATE Tb_Cre_Dispositivo 
SET 
	IMEI1 = '*' + IMEI1 
GO
-------------- UPDATE Clubpago PRD To QA --------------

--IF EXISTS (select*from Tb_Cat_SellerCenters WHERE Code ='CLUB_PAGO') 
--BEGIN
--   update Tb_Cat_SellerCenters
--   set PublicKey='QAcitycell',
--   PrivateKey='wVInWXi5lXx5XmX2p07DNQ==',
--   Url='https://qa.clubpago.site/',
--   Operator='c1tyc3ll2025',
--   Description='CPAPI_AGNT_V1'
--   where Code='CLUB_PAGO'
--END


IF EXISTS (select*from Tb_Cat_ExternalConnections WHERE Code ='CLUB_PAGO') 
BEGIN
   update Tb_Cat_ExternalConnections
   set PublicKey='QAcitycell',
   PrivateKey='wVInWXi5lXx5XmX2p07DNQ==',
   Url='https://qa.clubpago.site/',
   Operator='c1tyc3ll2025',
   Description='CPAPI_AGNT_V1'
   where Code='CLUB_PAGO'
END
GO

	IF EXISTS (select*from Tb_Cat_ExternalConnections WHERE Code ='PAYJOY') 
BEGIN
   update Tb_Cat_ExternalConnections
   set PublicKey='N/A',
   PrivateKey='1OgVk+xlBhBsauI9YYepnffOtfiIsVZKKmiH4CEKK/8EssZS54tDQg==',
   Url='https://partner-integration.sandbox.payjoy.com/partner-api'
   where Code='PAYJOY'
END

IF EXISTS (select*from Tb_Cat_ExternalConnections WHERE Code ='ARCADIAL') 
BEGIN
   update Tb_Cat_ExternalConnections
   set PublicKey='CTC12795',
   PrivateKey='fIj4uvArFyfaVOIXQd3O3A==',
   Url='https://dev.arcadial.lat'
   where Code='ARCADIAL'
END

-------------- UPDATE MoonFlow PRD To QA --------------
  update Tb_Cre_MoonFlowConfig
  set Valor = 'false'
  where Nombre ='ActiveProd'
  GO
--------------------Delte JObs--------------------------------------------------------
delete From [HangFire].[JobQueue]
delete from  [HangFire].[Job]
