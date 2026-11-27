
Create Table tblFatora
(
Fatora_ID bigint not null,
Fatora_Date datetime not null,
Fatora_ProductsNumb int not null
Constraint PK_Fatora primary key(Fatora_ID)
)
GO

Create Table tblProduct
(
Product_id bigint not null,
product_Name nvarchar(100) not null,
product_QTY int not null,
Product_PurchPrice varchar(100),
Product_SellPrice varchar(100),
product_total varchar(100)
constraint PK_Product_id primary key(Product_id)
)
GO

Create table tblFatoraItem --Bridge
(
Fatora_id bigint,
Product_id bigint,
Qty int
)
GO

Alter table tblFatoraItem --relation
add constraint fk_item_FatoraID foreign key (Fatora_id)
references tblFatora (Fatora_ID),
constraint fk_item_ProdID foreign key(Product_id)
references tblProduct (Product_id)
GO

Create table tbluser
(
userID int identity(1,1) not null,
username nvarchar(100),
user_password nvarchar(100)
)
GO

Create table tblOut
(
out_id int identity(1,100) not null,
out_ClientReportnumb Bigint not null,
out_ClientName nvarchar(100),
constraint pk_Outid primary key (out_id)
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
