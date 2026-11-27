
use InventoryDB
GO

Create Table tblFatora
(
Fatora_ID varchar(30) not null,
Fatora_Date datetime not null,
Constraint PK_Fatora primary key(Fatora_ID)
)
GO

Create Table tblProduct
(
Product_id varchar(30) not null,
product_Name nvarchar(100) not null,
product_QTY int not null,
Product_PurchPrice varchar(100),
Product_SellPrice varchar(100),
product_total varchar(100)
constraint PK_Product_id primary key(Product_id)
)
GO
alter table [dbo].[tblProduct]
add realQTY int

Create table tblFatoraItem --Bridge
(
FatoraItem int identity(1,1) not null primary key,
Fatora_id varchar(50),
Product_id varchar(50)
)
GO


select * from tblFatoraItem

Alter table tblFatoraItem --relation
add constraint fk_item_FatoraID foreign key (Fatora_id)
references tblFatora (Fatora_ID),
constraint fk_item_ProdID foreign key(Product_id)
references tblProduct (ID)
GO

Create table tbluser
(
userID int identity(1,1) not null,
username nvarchar(100),
user_password nvarchar(100)
)
GO

Create table tblClient
(
out_ClientReportnumb varchar(50) not null,
out_ClientName nvarchar(100),
constraint pk_Outid primary key (out_ClientReportnumb)
)
GO

create table tblOutItem --Bridge
(
out_id int not null,
Product_id Bigint not null
)
GO

Alter table tblOutItem --relation
add constraint fk_OutItem_out_id foreign key (out_id)
references tblOut (out_id),
constraint fk_Outitem_ProdID foreign key(Product_id)
references tblProduct (Product_id)
GO

Create table tblCompanyReturns
(
trash_id int identity(1000,1) not null,
trash_ClientReportnumb bigint not null,
Fatora_ID bigint,
trash_date datetime ,
Product_id bigint ,
product_Name nvarchar(100) ,
product_QTY int 
constraint pk_trash_id primary key (trash_id)
)
Go

Create table tblStore
(
S_id int,
S_name nvarchar(100),
S_Ownername varchar(100),
S_Telephone varchar(11)
)


/*select distinct fitem.Fatora_ID,p.Product_id,p.product_Name
,p.Product_SellPrice
from tblProduct as p 
inner join tblFatora as f 
ON f.Fatora_ID = 9402313562
left join tblFatoraItem as fitem
ON p.Product_id = fitem.Product_id*/

/*select * from tblProduct as p inner join tblFatoraItem as fitem
on p.Product_id= fitem.Product_id inner join tblFatora as f
on fitem.Fatora_ID = 9402313562*/

--get all order for specific fatora
select fitem.Fatora_id,p.Product_id, p.product_Name,p.product_QTY,p.Product_PurchPrice,p.Product_SellPrice,p.product_total
from tblProduct as p inner join tblFatoraItem as fitem
on p.Product_id= fitem.Product_id and fitem.Fatora_ID = 114
--9402147562 9402311601 9402313562




select * from tblFatoraItem
select *  from tblFatora
select * from tblProduct



insert into tblProduct(Product_id,product_Name,[product_QTY],Product_PurchPrice,Product_SellPrice,product_total)
values (100406784,'شاشة ديجwwwwيتال سيلفر',15,13.16,15,197.4)

/*select * from tblFatoraItem as ft inner join tblFatora 
on ft.Fatora_id = tblFatora.Fatora_ID --return items has same fatora id*/


Create proc Sp_InsertFatoraItem

@Fatora_id varchar(50),
@Product_id varchar(50),
@QTY int
as
Begin
	insert into tblFatoraItem(Fatora_id,Product_id,QTY)
	values(@Fatora_id,@Product_id,@QTY)
End

select *from tblFatoraItem
select * from tblFatora


--get real data for fatora without any operations
select
p.Product_id,
p.product_Name,
p.realQTY,
p.Product_PurchPrice,
p.Product_SellPrice,
p.product_total
from tblProduct as p where p.Fatora_id= '44148'

Create proc InsertFatora
@Fatora_ID varchar(50),
@Fatora_Date datetime,
@message varchar(50) out
as
BEGIN
	Insert into tblFatora
	(Fatora_ID,Fatora_Date)
	values
	(@Fatora_ID,@Fatora_Date)
	SET @message='Done!'
END


Create proc InsertProduct
 @Product_id bigint
 ,@product_Name nvarchar(100)
 ,@product_QTY int
 ,@Product_PurchPrice varchar(100)
 ,@Product_SellPrice varchar(100)
 ,@product_total varchar(100)
 ,@fatora_id bigint
 as
BEGIN
	INSERT INTO tblProduct
		( 
		   Product_id,
		   product_Name,
		   product_QTY,
		   Product_PurchPrice,
		   Product_SellPrice,
		   product_total,
		   fatora_id)
           
     VALUES
           (
		   @Product_id,
		   @product_Name,
		   @product_QTY,
		   @Product_PurchPrice,@Product_SellPrice,@product_total,@fatora_id)
END
go


Create proc Sp_VerifyFatoraID
@Fatora_ID bigint
as
select * from tblFatora where Fatora_ID=@Fatora_ID
go


Create proc Sp_VerifyProductID
@Product_id bigint
as
select * from tblProduct where Product_id=@Product_id
go

CREATE PROC Sp_VerifyClient
@ClientID varchar(50)
AS
SELECT * FROM tblClient WHERE out_ClientReportnumb=@ClientID
GO

Create proc Sp_GetAllProducts
as
select p.fatora_id as 'رقم الفاتورة'
,p.Product_id as 'الصنف'
,p.product_Name as 'الوصف'
,p.product_QTY as 'الكمية'
,p.Product_PurchPrice as 'سعر الشراء'
,p.Product_SellPrice as  'سعر البيع'
,p.product_total as 'اجمالي'
from tblProduct as p

Create proc Sp_GetAllFatora
as
Select fat.Fatora_ID as 'رقم الفاتورة'
,fat.Fatora_Date as 'تاريخ قدومها'
from tblFatora as  fat
go


Create proc Sp_Searchfatora
@Fatora_ID varchar(50)
as
Select fat.Fatora_ID as 'رقم الفاتورة'
,fat.Fatora_Date as 'تاريخ قدومها' 
from tblFatora as  fat
where 
Fatora_ID like '%'+ @Fatora_ID +'%'


Create proc Sp_SearchProduct
@Product_id varchar(50)
as
Select p.fatora_id as 'رقم الفاتورة'
,p.Product_id as 'الصنف'
,p.product_Name as 'الوصف' 
,p.product_QTY as 'الكمية'
,p.Product_PurchPrice as 'سعر الشراء'
,p.Product_SellPrice as 'سعر البيع'
,p.product_total as 'اجمالي'
from tblProduct as  p
where 
p.fatora_id+
p.Product_id+
p.product_Name+
convert(varchar,p.product_QTY)+
p.Product_PurchPrice+
p.Product_SellPrice
like '%'+ @Product_id +'%'


Create proc Sp_deleteProduct
@Product_id varchar(50)
as
delete from tblProduct where Product_id=@Product_id
select * from tblProduct where Product_id='100206784'



Create PROC Sp_UpdateProduct
 @fatora_id varchar(50),
 @Product_id varchar(50),
 @product_Name nvarchar(100),
 @product_QTY int,
 @Product_PurchPrice varchar(100),
 @Product_SellPrice varchar(100),
 @product_total varchar(100)
as
UPDATE tblProduct
 set fatora_id=@fatora_id,
 Product_id= @Product_id ,
 product_Name = @product_Name,
 product_QTY=@product_QTY ,
 Product_PurchPrice= @Product_PurchPrice ,
 Product_SellPrice = @Product_SellPrice ,
 product_total= @product_total
 WHERE Product_id=@Product_id


 Create table tblCash
 (
 Cash_id int identity not null,
 out_ClientReportnumb varchar(50),
 product_id varchar(50),
 price decimal(18,2),
 QTY int,
 sdate datetime,
 total decimal(18,2),
 constraint pk_cash primary key (Cash_id)
 )

 alter table tblCash
 add constraint fk_cash_product foreign key(product_id)
 references tblProduct (Product_id)
 
 alter table tblCash
 add constraint fk_cash_Client foreign key(out_ClientReportnumb)
 references tblClient (out_ClientReportnumb)

 create proc Sp_insertClient
 @out_ClientReportnumb varchar(50),
 @out_ClientName nvarchar(100)
 as
 Insert into tblClient(out_ClientReportnumb,out_ClientName)
 values(@out_ClientReportnumb,@out_ClientName)

 select * from tblClient
 Create proc Sp_InsertCash
 @out_ClientReportnumb varchar(50),
 @product_id varchar(50),
 @price decimal(18,2),
 @QTY int,
 @sdate datetime,
 @total decimal(18,2)
 as
 insert into tblCash(out_ClientReportnumb,
 product_id, price , QTY ,sdate , total )
 values(@out_ClientReportnumb,@product_id,@price,@QTY,@sdate,@total)

 alter table tblProduct
 add f_status int

 Select fat.Fatora_ID ,fat.Fatora_Date 
 from tblFatora as fat 
 where f_status = 1 and Fatora_ID like '%1234%'

 Create proc Sp_deleteFat
 @Fatora_ID varchar(50),
 @f_status int
 as
 update tblFatora
 set f_status = 0
 where Fatora_ID='1471'
 go


 update tblFatora
 set f_status = 0
 where Fatora_ID='1471'

 update tblProduct
 set f_status=1
 where fatora_id='1471'

 update tblProduct
 set pf_status=1
 where Product_id='1471'


 select p.fatora_id as 'رقم الفاتورة'
,p.Product_id as 'الصنف'
,p.product_Name as 'الوصف'
,p.product_QTY as 'الكمية'
,p.Product_PurchPrice as 'سعر الشراء'
,p.Product_SellPrice as  'سعر البيع'
,p.product_total as 'اجمالي'
from tblProduct as p
where p.f_status=1

select * from tblProduct where fatora_id='12014'

 update tblProduct set f_status = 0 where fatora_id = '4324'

 select * from tblProduct where Fatora_ID='258'
 select * from tblFatora where Fatora_ID='258'

 SELECT * FROM tblProduct AS p WHERE p.Product_id = '644'

 select p.fatora_id,
 p.Product_id,
 p.product_Name,
 p.product_QTY,
 p.Product_PurchPrice,
 p.Product_SellPrice ,
 p.product_total 
 from tblProduct as p where 
 p.pf_status=1 and p.f_status=1 and Fatora_ID+Product_id+product_Name like '%644%' 

 SELECT * FROM tblClient

 DELETE FROM tblClient WHERE
 out_ClientReportnumb ='324324'

 select * from tblCash

 SELECT * FROM tblCash WHERE out_ClientReportnumb=@out_ClientReportnumb AND product_id=@product_id

 SELECT c.product_id,c.fatora_id,p.product_Name,c.price,c.QTY,c.total FROM tblCash AS c inner join tblProduct AS p ON c.product_id=p.Product_id WHERE c.out_ClientReportnumb LIKE @out_ClientReportnumb

 select p.fatora_id from tblProduct as p

 alter table tblCash
 add C_Status varchar(50)

 select * from tblProduct where Product_id='1000327324'
 select * from tblCash where product_id='1000327324'

 update tblCash 
 set C_Status='Pending'

SELECT * FROM tblCash where product_id='100006784'
SELECT * FROM tblClient
DELETE FROM tblClient 
WHERE out_ClientReportnumb='14525'

SELECT TOP 1 transno FROM tblCash WHERE transno LIKE '" + sdate + "%' ORDER BY Cash_id desc


SELECT * FROM tblProduct as p where Product_id='1000327324'

SELECT c.Cash_id, c.transno, c.product_id,c.out_ClientReportnumb,c.price, c.QTY, c.sdate, c.total, c.C_Status, p.fatora_id, p.product_Name FROM tblCash AS c INNER JOIN tblProduct AS p ON p.Product_id=c.product_id WHERE c.transno LIKE '202210221017'

select * from tblStore


Create proc Sp_insertStore
 @S_id int
,@S_name nvarchar(100)
,@S_Ownername varchar(100)
,@S_Telephone varchar(100)
 AS
BEGIN
	INSERT INTO tblStore(S_id,  S_name,  S_Ownername,  S_Telephone)     
    VALUES(@S_id,  @S_name,  @S_Ownername,  @S_Telephone)
END
GO


Create PROC Sp_UpdateStore
  @S_name nvarchar(100)
 ,@S_id int
 ,@S_Ownername varchar(100)
 ,@S_Telephone varchar(100)
  as
	UPDATE tblStore
	set 
	S_name = @S_name ,
	S_id = @S_id,
	S_Ownername = @S_Ownername ,
	S_Telephone = @S_Telephone
	WHERE S_id = @S_id
 

Create proc Sp_SearchClient
@out_ClientReportnumb VARCHAR(50)
AS
SELECT c.out_ClientName AS 'اسم العميل'
,c.out_ClientReportnumb AS 'رقم البلاغ'
FROM tblClient AS  c
WHERE 
c.out_ClientName + c.out_ClientReportnumb
LIKE '%'+ @out_ClientReportnumb +'%'

 
 CREATE PROC Sp_GetAllClients
as
SELECT c.out_ClientName AS 'اسم العميل'
,c.out_ClientReportnumb AS 'رقم البلاغ'
FROM tblClient AS c
go

Create PROC Sp_DeleteClient
@ID varchar(50)
AS
BEGIN
	DELETE FROM tblClient 
	WHERE out_ClientReportnumb = @ID
END

CREATE PROC Sp_UpdateClient
@ID varchar(50),
@name varchar(100)
  as
  BEGIN
	UPDATE tblClient
	set 
	out_ClientReportnumb = @ID ,
	out_ClientName = @name
	WHERE out_ClientReportnumb = @ID
  END




  /*SELECT c.pcode, p.pdesc, c.price, sum(c.qty) as qty, SUM(c.disc) AS disc, SUM(c.total) AS total " +
                        "FROM tbCart AS c INNER JOIN tbProduct AS p ON c.pcode=p.pcode " +
                        "WHERE status LIKE 'Sold' AND sdate BETWEEN '" + dtFromSoldItems.Value.ToString() + "' " +
                        "AND '" + dtToSoldItems.Value.ToString() + "' GROUP BY c.pcode, p.pdesc, c.price"*/

SELECT p.fatora_id, c.product_id, p.product_Name, c.price, sum(c.QTY) AS qty ,SUM(c.total) AS Total 
FROM tblCash AS c INNER JOIN tblProduct AS p ON c.product_id = p.Product_id 
WHERE C_Status LIKE 'Sold' AND sdate BETWEEN '2022-10-21'  AND '2022-10-22' 
GROUP BY p.fatora_id, c.product_id , p.product_Name, c.price

select * from tblProduct where Product_id= '5555'

SELECT fat.Fatora_ID ,fat.Fatora_Date  FROM tblFatora AS  fat

SELECT fat.Fatora_ID ,fat.Fatora_Date  FROM tblFatora AS fat WHERE f_status = 1
SELECT fat.Fatora_ID ,fat.Fatora_Date  FROM tblFatora AS fat WHERE f_status = 1

SELECT p.Product_id,p.product_Name,p.realQTY,p.product_QTY,p.Product_PurchPrice ,p.Product_SellPrice,p.product_total 
FROM tblProduct AS p 
where p.Fatora_id ='12014'



Create proc Sp_SearchUser
@userID INT
AS
SELECT u.username  AS 'الإسم'
,u.user_password AS 'كلمة المرور'
,u.name AS 'اسم المستخدم'
FROM tbluser AS  u
WHERE 
u.username + u.name
LIKE '%'+ @userID +'%'

 
 CREATE PROC Sp_GetAllUsers
 AS
 SELECT u.userID AS 'كود المستخدم',
 u.username AS 'الإسم'
 ,u.user_password AS 'كلمة المرور'
 ,u.name AS 'اسم المستخدم'
 FROM tbluser AS u

 CREATE PROC Sp_InsertUser
 @username VARCHAR(50),
 @user_password NVARCHAR(100),
 @name NVARCHAR(100)
 AS
 BEGIN
	INSERT INTO tbluser(username,user_password,name)
	VALUES(@username,@user_password,@name) 
 END
 GO


CREATE PROC Sp_DeleteUser
@ID VARCHAR(50)
AS
BEGIN
	DELETE FROM tbluser 
	WHERE userID = @ID
END
GO

CREATE PROC Sp_UpdateUser
@ID varchar(50),
@username varchar(50),
@userpass varchar(50),
@name varchar(100)
  AS
  BEGIN
	UPDATE tbluser
	set 
	username = @username,
	user_password = @userpass,
	name = @name
	WHERE userID = @ID
  END
  GO


  delete from tblProduct where Product_id='100206784'

  ALTER TABLE tblCash
  add ID int identity(1,1)

ALTER TABLE tblCash
ADD Constraint fk_Cash_productss FOREIGN KEY (ID)
REFERENCES tblProduct(ID);


delete from tblCash where product_id='100206784'
delete from tblFatoraItem where Product_id='100206784'


Create Table tblProduct
(
ID int primary key identity (1,1),
Product_id varchar(50) not null,
product_Name nvarchar(100) not null,
product_QTY int not null,
realQTY int,
Product_PurchPrice varchar(100),
Product_SellPrice varchar(100),
product_total varchar(100),
fatora_id varchar(30),
pf_status int default(1),
f_status int default(1)
)

Create table tblClient
(
	out_ClientReportnumb varchar(50) Primary Key not null,
	out_ClientName nvarchar(100),
)


create table tblCash(
Cash_id int primary key identity (1,1),
ProductID int,
transno varchar(50),
out_ClientReportnumb varchar(50),
product_id varchar(50),
price decimal(18,2),
QTY int,
sdate date,
total decimal(18,2),
C_Status varchar(50),
fatora_id varchar(50)
)

select * from  tblCash

 
select * from tblProduct


alter table tblProduct 
add ID int identity(1,1) primary key

CREATE PROC Sp_User
AS
BEGIN
SELECT m.NWC_Subscriber_File_Id AS 'رقم الهوية',
m.NWC_Subscriber_File_Name AS 'الاسم',
m.NWC_Subscriber_File_City AS 'المدينة',
m.NWC_Subscriber_File_Area AS 'الحي',
m.NWC_Subscriber_File_Mobile AS 'رقم الجوال'
FROM NWC_Subscriber_File as m
END
