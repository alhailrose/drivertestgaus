-- POC Driver Database Setup
-- PostgreSQL 17

-- Create database (already created by docker-compose)
-- CREATE DATABASE pocdriver;

-- Connect to database
\c pocdriver;

-- Enable extensions
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

-- Products Table (untuk CRUD, bulk ops, concurrency testing)
CREATE TABLE IF NOT EXISTS products (
    id SERIAL PRIMARY KEY,
    name VARCHAR(200) NOT NULL,
    description TEXT,
    price DECIMAL(18,2) NOT NULL,
    stock_quantity INT NOT NULL DEFAULT 0,
    is_active BOOLEAN NOT NULL DEFAULT true,
    created_at TIMESTAMP NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMP NOT NULL DEFAULT NOW(),
    -- xmin is used for concurrency/rowversion testing
    CONSTRAINT chk_price CHECK (price >= 0),
    CONSTRAINT chk_stock CHECK (stock_quantity >= 0)
);

-- Customers Table (untuk relationships, JSON testing)
CREATE TABLE IF NOT EXISTS customers (
    id SERIAL PRIMARY KEY,
    first_name VARCHAR(100) NOT NULL,
    last_name VARCHAR(100) NOT NULL,
    email VARCHAR(255) UNIQUE NOT NULL,
    phone VARCHAR(20),
    address JSONB,  -- untuk JSON testing
    created_at TIMESTAMP NOT NULL DEFAULT NOW(),
    CONSTRAINT chk_email CHECK (email ~* '^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$')
);

-- Orders Table (untuk relationships, transactions)
CREATE TABLE IF NOT EXISTS orders (
    id SERIAL PRIMARY KEY,
    customer_id INT NOT NULL,
    order_date TIMESTAMP NOT NULL DEFAULT NOW(),
    total_amount DECIMAL(18,2) NOT NULL DEFAULT 0,
    status VARCHAR(50) NOT NULL DEFAULT 'pending',
    metadata JSONB,  -- untuk JSON operators testing
    created_at TIMESTAMP NOT NULL DEFAULT NOW(),
    CONSTRAINT fk_customer FOREIGN KEY (customer_id) REFERENCES customers(id) ON DELETE CASCADE,
    CONSTRAINT chk_total CHECK (total_amount >= 0),
    CONSTRAINT chk_status CHECK (status IN ('pending', 'processing', 'completed', 'cancelled'))
);

-- Order Items (untuk composite PK, relationships)
CREATE TABLE IF NOT EXISTS order_items (
    order_id INT NOT NULL,
    product_id INT NOT NULL,
    quantity INT NOT NULL,
    unit_price DECIMAL(18,2) NOT NULL,
    subtotal DECIMAL(18,2) GENERATED ALWAYS AS (quantity * unit_price) STORED,
    PRIMARY KEY (order_id, product_id),
    CONSTRAINT fk_order FOREIGN KEY (order_id) REFERENCES orders(id) ON DELETE CASCADE,
    CONSTRAINT fk_product FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE RESTRICT,
    CONSTRAINT chk_quantity CHECK (quantity > 0),
    CONSTRAINT chk_unit_price CHECK (unit_price >= 0)
);

-- Test Table untuk connection/connectivity testing
CREATE TABLE IF NOT EXISTS connection_tests (
    id SERIAL PRIMARY KEY,
    test_name VARCHAR(100) NOT NULL,
    test_timestamp TIMESTAMP NOT NULL DEFAULT NOW(),
    connection_id TEXT,
    is_successful BOOLEAN NOT NULL DEFAULT true
);

-- Indexes
CREATE INDEX IF NOT EXISTS idx_products_name ON products(name);
CREATE INDEX IF NOT EXISTS idx_products_price ON products(price);
CREATE INDEX IF NOT EXISTS idx_products_active ON products(is_active);
CREATE INDEX IF NOT EXISTS idx_customers_email ON customers(email);
CREATE INDEX IF NOT EXISTS idx_customers_name ON customers(last_name, first_name);
CREATE INDEX IF NOT EXISTS idx_orders_customer ON orders(customer_id);
CREATE INDEX IF NOT EXISTS idx_orders_status ON orders(status);
CREATE INDEX IF NOT EXISTS idx_orders_date ON orders(order_date);
CREATE INDEX IF NOT EXISTS idx_orders_metadata ON orders USING GIN(metadata jsonb_path_ops);
CREATE INDEX IF NOT EXISTS idx_customers_address ON customers USING GIN(address jsonb_path_ops);

-- Stored Procedures untuk Group F testing

-- 1. SP dengan IN params - Get products by price range
CREATE OR REPLACE FUNCTION get_products_by_price(
    min_price DECIMAL,
    max_price DECIMAL
)
RETURNS TABLE(
    id INT,
    name VARCHAR,
    price DECIMAL,
    stock_quantity INT
) AS $$
BEGIN
    RETURN QUERY
    SELECT p.id, p.name, p.price, p.stock_quantity
    FROM products p
    WHERE p.price BETWEEN min_price AND max_price
      AND p.is_active = true
    ORDER BY p.price;
END;
$$ LANGUAGE plpgsql;

-- 2. SP yang return scalar - Get total orders for customer
CREATE OR REPLACE FUNCTION get_total_orders(cust_id INT)
RETURNS INT AS $$
DECLARE
    total INT;
BEGIN
    SELECT COUNT(*) INTO total
    FROM orders
    WHERE customer_id = cust_id;
    RETURN total;
END;
$$ LANGUAGE plpgsql;

-- 3. SP untuk testing RETURNING - Insert product and return ID
CREATE OR REPLACE FUNCTION insert_product(
    p_name VARCHAR,
    p_description TEXT,
    p_price DECIMAL,
    p_stock INT
) RETURNS INT AS $$
DECLARE
    new_id INT;
BEGIN
    INSERT INTO products(name, description, price, stock_quantity)
    VALUES(p_name, p_description, p_price, p_stock)
    RETURNING id INTO new_id;
    RETURN new_id;
END;
$$ LANGUAGE plpgsql;

-- 4. SP untuk bulk operations testing
CREATE OR REPLACE FUNCTION update_product_prices(
    price_increase_percent DECIMAL
) RETURNS TABLE(
    id INT,
    old_price DECIMAL,
    new_price DECIMAL
) AS $$
BEGIN
    RETURN QUERY
    UPDATE products p
    SET price = p.price * (1 + price_increase_percent / 100),
        updated_at = NOW()
    RETURNING p.id, p.price / (1 + price_increase_percent / 100) as old_price, p.price as new_price;
END;
$$ LANGUAGE plpgsql;

-- 5. SP dengan transaction untuk testing
CREATE OR REPLACE FUNCTION process_order(
    p_customer_id INT,
    p_product_id INT,
    p_quantity INT
) RETURNS INT AS $$
DECLARE
    v_order_id INT;
    v_unit_price DECIMAL;
    v_total DECIMAL;
BEGIN
    -- Check stock
    SELECT price INTO v_unit_price
    FROM products
    WHERE id = p_product_id AND stock_quantity >= p_quantity;
    
    IF v_unit_price IS NULL THEN
        RAISE EXCEPTION 'Insufficient stock or product not found';
    END IF;
    
    -- Calculate total
    v_total := v_unit_price * p_quantity;
    
    -- Create order
    INSERT INTO orders(customer_id, total_amount, status)
    VALUES(p_customer_id, v_total, 'pending')
    RETURNING id INTO v_order_id;
    
    -- Create order item
    INSERT INTO order_items(order_id, product_id, quantity, unit_price)
    VALUES(v_order_id, p_product_id, p_quantity, v_unit_price);
    
    -- Update stock
    UPDATE products
    SET stock_quantity = stock_quantity - p_quantity,
        updated_at = NOW()
    WHERE id = p_product_id;
    
    RETURN v_order_id;
END;
$$ LANGUAGE plpgsql;

-- Grant permissions
GRANT ALL PRIVILEGES ON ALL TABLES IN SCHEMA public TO postgres;
GRANT ALL PRIVILEGES ON ALL SEQUENCES IN SCHEMA public TO postgres;
GRANT EXECUTE ON ALL FUNCTIONS IN SCHEMA public TO postgres;

-- Success message
DO $$
BEGIN
    RAISE NOTICE 'Database setup completed successfully!';
END $$;
