USE master;
GO
IF DB_ID('HovSalad') IS NOT NULL
BEGIN
    ALTER DATABASE [HovSalad] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [HovSalad];
END
GO
CREATE DATABASE [HovSalad];
GO
USE [HovSalad];


CREATE TABLE [Category] (
    categoryID          INT                 IDENTITY PRIMARY KEY
    ,categoryName       VARCHAR(50)         NOT NULL
);

CREATE TABLE [Ingredient] (
    ingredientID        INT                 IDENTITY PRIMARY KEY
    ,categoryID         INT                 NOT NULL
    ,ingredientName     VARCHAR(100)        NOT NULL
    ,price              DECIMAL(10,2)       NOT NULL
    ,CONSTRAINT FK_Ingredient_Category FOREIGN KEY (categoryID) REFERENCES [Category](categoryID)
    ,CONSTRAINT CK_Price CHECK (price >= 0)
);

CREATE TABLE [CustomerOrder] (
    customerOrderID     INT                IDENTITY PRIMARY KEY
    ,customerOrderCode  VARCHAR(30)        NOT NULL             -- YYMMDD-HHMMSS-XXXXXX
    ,customerName       VARCHAR(100)       NOT NULL
    ,totalPrice         DECIMAL(10,2)      NOT NULL
    ,orderDate          DATETIME           DEFAULT GETDATE()
    ,CONSTRAINT UQ_CustomerOrderCode UNIQUE (customerOrderCode)
);

CREATE TABLE [OrderItems] (
    orderItemsID        INT                 IDENTITY PRIMARY KEY
    ,customerOrderID    INT                 NOT NULL
    ,itemType           VARCHAR(50)         NOT NULL            -- Salad / Protein Bowl
    ,quantity           INT NOT NULL,
    CONSTRAINT FK_OrderItems_CustomerOrder FOREIGN KEY (customerOrderID) REFERENCES [CustomerOrder](customerOrderID),
    CONSTRAINT CK_OrderItems_Quantity CHECK (quantity > 0)
);

CREATE TABLE [ItemIngredients] (
    itemIngredientsID   INT                 IDENTITY PRIMARY KEY
    ,orderItemsID       INT                 NOT NULL
    ,ingredientID       INT                 NOT NULL
    ,quantity           INT                 NOT NULL
    ,CONSTRAINT FK_ItemIngredients_OrderItems FOREIGN KEY (orderItemsID) REFERENCES [OrderItems](orderItemsID)
    ,CONSTRAINT FK_ItemIngredients_Ingredient FOREIGN KEY (ingredientID) REFERENCES [Ingredient](ingredientID)
    ,CONSTRAINT CK_ItemIngredients_Quantity CHECK (quantity > 0)
    ,CONSTRAINT UQ_ItemIngredient UNIQUE (orderItemsID, ingredientID)
);

INSERT INTO Category (categoryName) VALUES
('Base')
,('Protein')
,('Vegetable')
,('Topping')
,('Dressing');

INSERT INTO Ingredient (ingredientName, categoryID, price) VALUES
-- Base
('Rice', 1, 10000)
,('Lettuce', 1, 8000)

-- Protein
,('Chicken Breast', 2, 15000)
,('Beef Slice', 2, 18000)
,('Tofu', 2, 12000)

-- Vegetable
,('Tomato', 3, 5000)
,('Cucumber', 3, 4000)
,('Corn', 3, 6000)

-- Topping
,('Cheese', 4, 7000)
,('Croutons', 4, 5000)
,('Boiled Egg', 4, 6000)

-- Dressing
,('Caesar Dressing', 5, 3000)
,('Sesame Dressing', 5, 3500)
,('Chili Sauce', 5, 2500);


INSERT INTO CustomerOrder (customerName, totalPrice, orderDate, customerOrderCode)
VALUES
('Alice', 138000, GETDATE(), '260415-083704-727037')
,('Bob', 32500, GETDATE(), '260415-083704-D3DB80')
,('Charlie', 124500, GETDATE(), '260415-083704-3756A8');

INSERT INTO OrderItems (customerOrderID, itemType, quantity) VALUES
-- Alice
(1, 'Salad', 1)
,(1, 'Protein Bowl', 2)

-- Bob
,(2, 'Salad', 1)

-- Charlie
,(3, 'Protein Bowl', 1)
,(3, 'Salad', 3);


INSERT INTO ItemIngredients (orderItemsID, ingredientID, quantity) VALUES

-- Alice - Salad
(1, 2, 1)  -- Lettuce
,(1, 6, 1)  -- Tomato
,(1, 7, 1)  -- Cucumber
,(1, 9, 1)  -- Cheese
,(1, 12, 1) -- Caesar Dressing

-- Alice - Protein Bowl (qty 2)
,(2, 1, 1)  -- Rice
,(2, 3, 2)  -- Chicken (double protein)
,(2, 8, 1)  -- Corn
,(2, 11, 1) -- Boiled Egg
,(2, 13, 1) -- Sesame Dressing

-- Bob - Salad
,(3, 2, 1)  -- Lettuce
,(3, 5, 1)  -- Tofu
,(3, 6, 1)  -- Tomato
,(3, 10, 1) -- Croutons
,(3, 14, 1) -- Chili Sauce

-- Charlie - Protein Bowl
,(4, 1, 1)  -- Rice
,(4, 4, 1)  -- Beef
,(4, 8, 2)  -- Corn
,(4, 13, 1) -- Sesame

-- Charlie - Salad (qty 3)
,(5, 2, 1)  -- Lettuce
,(5, 6, 1)  -- Tomato
,(5, 7, 1)  -- Cucumber
,(5, 9, 1)  -- Cheese
,(5, 12, 1);-- Caesar Dressing

