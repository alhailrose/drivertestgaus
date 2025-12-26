-- Seed Data for Testing
\c pocdriver;

-- Insert test products
INSERT INTO products (name, description, price, stock_quantity) VALUES
('Laptop Dell XPS 13', 'High-performance ultrabook', 1299.99, 50),
('iPhone 15 Pro', 'Latest Apple smartphone', 999.99, 100),
('Samsung Galaxy S24', 'Android flagship phone', 849.99, 75),
('Sony WH-1000XM5', 'Noise-canceling headphones', 399.99, 200),
('iPad Pro 12.9"', 'Professional tablet', 1099.99, 30),
('MacBook Pro 16"', 'Professional laptop for creators', 2499.99, 25),
('AirPods Pro', 'Wireless earbuds with ANC', 249.99, 150),
('Dell UltraSharp Monitor', '27-inch 4K display', 549.99, 40),
('Logitech MX Master 3', 'Ergonomic wireless mouse', 99.99, 120),
('Mechanical Keyboard', 'RGB gaming keyboard', 149.99, 80);

-- Insert test customers (Sprint 1 + Sprint 2)
INSERT INTO customers (first_name, last_name, email, phone, address) VALUES
('John', 'Doe', 'john.doe@example.com', '+1234567890', 
 '{"street": "123 Main St", "city": "New York", "state": "NY", "zip": "10001", "country": "USA"}'::jsonb),
('Jane', 'Smith', 'jane.smith@example.com', '+1234567891',
 '{"street": "456 Oak Ave", "city": "Los Angeles", "state": "CA", "zip": "90001", "country": "USA"}'::jsonb),
('Bob', 'Johnson', 'bob.johnson@example.com', '+1234567892',
 '{"street": "789 Pine Rd", "city": "Chicago", "state": "IL", "zip": "60601", "country": "USA"}'::jsonb),
('Alice', 'Williams', 'alice.williams@example.com', '+1234567893',
 '{"street": "321 Elm St", "city": "Houston", "state": "TX", "zip": "77001", "country": "USA"}'::jsonb),
('Charlie', 'Brown', 'charlie.brown@example.com', '+1234567894',
 '{"street": "654 Maple Dr", "city": "Phoenix", "state": "AZ", "zip": "85001", "country": "USA"}'::jsonb),
-- Sprint 2: Indonesian customers with JSON address
('Alice', 'Johnson', 'alice.johnson@example.com', '+62811111111', 
 '{"city": "Jakarta", "district": "Central Jakarta", "postalCode": "10110", "street": "Jl. Sudirman No. 123"}'::jsonb),
('Bob', 'Smith', 'bob.smith@example.com', '+62822222222',
 '{"city": "Jakarta", "district": "South Jakarta", "postalCode": "12190", "street": "Jl. Gatot Subroto No. 45"}'::jsonb),
('Charlie', 'Brown', 'charlie.brown.id@example.com', '+62833333333',
 '{"city": "Bandung", "district": "Bandung Utara", "postalCode": "40132", "street": "Jl. Dago No. 78"}'::jsonb),
('Diana', 'Prince', 'diana.prince@example.com', '+62844444444',
 '{"city": "Surabaya", "district": "Surabaya Pusat", "postalCode": "60271", "street": "Jl. Tunjungan No. 90"}'::jsonb),
('Eve', 'Anderson', 'eve.anderson@example.com', '+62855555555',
 '{"city": "Jakarta", "district": "West Jakarta", "postalCode": "11470", "street": "Jl. Panjang No. 56"}'::jsonb);

-- Insert test orders (Sprint 1 + Sprint 2)
INSERT INTO orders (customer_id, total_amount, status, metadata) VALUES
(1, 1299.99, 'completed', '{"payment_method": "credit_card", "shipping": "express"}'::jsonb),
(2, 999.99, 'processing', '{"payment_method": "paypal", "shipping": "standard"}'::jsonb),
(3, 1949.98, 'completed', '{"payment_method": "credit_card", "shipping": "express"}'::jsonb),
(1, 649.98, 'pending', '{"payment_method": "debit_card", "shipping": "standard"}'::jsonb),
(4, 2749.98, 'completed', '{"payment_method": "bank_transfer", "shipping": "express"}'::jsonb),
-- Sprint 2: Orders with more metadata
(6, 1500.00, 'completed', '{"source": "web", "payment": "credit_card", "notes": "Fast delivery requested"}'::jsonb),
(6, 2300.00, 'completed', '{"source": "mobile", "payment": "bank_transfer", "notes": "Gift wrap"}'::jsonb),
(7, 800.00, 'completed', '{"source": "web", "payment": "credit_card"}'::jsonb),
(8, 1200.00, 'processing', '{"source": "mobile", "payment": "e-wallet", "notes": "Urgent"}'::jsonb),
(9, 3500.00, 'pending', '{"source": "web", "payment": "credit_card", "notes": "Corporate order"}'::jsonb),
(10, 950.00, 'completed', '{"source": "mobile", "payment": "bank_transfer"}'::jsonb),
(6, 1800.00, 'pending', '{"source": "web", "payment": "credit_card"}'::jsonb);

-- Insert order items (Sprint 1 + Sprint 2)
INSERT INTO order_items (order_id, product_id, quantity, unit_price) VALUES
(1, 1, 1, 1299.99),  -- John bought Laptop
(2, 2, 1, 999.99),   -- Jane bought iPhone
(3, 3, 1, 849.99),   -- Bob bought Samsung
(3, 4, 1, 399.99),   -- Bob also bought headphones
(3, 7, 3, 249.99),   -- Bob bought 3 AirPods
(4, 9, 2, 99.99),    -- John bought 2 mice
(4, 10, 3, 149.99),  -- John bought 3 keyboards
(5, 6, 1, 2499.99),  -- Alice bought MacBook
(5, 8, 1, 549.99),   -- Alice bought monitor
-- Sprint 2: More order items
(6, 1, 1, 1299.99),  -- Alice J bought Laptop
(6, 4, 1, 399.99),   -- Alice J bought headphones
(7, 2, 1, 999.99),   -- Bob S bought iPhone
(8, 3, 1, 849.99),   -- Charlie B bought Samsung
(8, 7, 2, 249.99),   -- Charlie B bought 2 AirPods
(9, 6, 1, 2499.99),  -- Diana bought MacBook
(9, 8, 1, 549.99),   -- Diana bought monitor
(10, 9, 3, 99.99),   -- Eve bought 3 mice
(11, 10, 2, 149.99), -- Alice J bought 2 keyboards
(11, 5, 1, 1099.99); -- Alice J bought iPad

-- Insert connection test records
INSERT INTO connection_tests (test_name, connection_id, is_successful) VALUES
('Initial Connection Test', 'conn_001', true),
('Pool Test 1', 'conn_002', true),
('Pool Test 2', 'conn_003', true);

-- Display summary
SELECT 
    'Products' as table_name, 
    COUNT(*) as record_count 
FROM products
UNION ALL
SELECT 'Customers', COUNT(*) FROM customers
UNION ALL
SELECT 'Orders', COUNT(*) FROM orders
UNION ALL
SELECT 'Order Items', COUNT(*) FROM order_items
UNION ALL
SELECT 'Connection Tests', COUNT(*) FROM connection_tests;

-- Success message
DO $$
BEGIN
    RAISE NOTICE 'Seed data inserted successfully!';
END $$;

-- Update order totals based on order items
UPDATE orders o
SET total_amount = (
    SELECT COALESCE(SUM(subtotal), 0)
    FROM order_items oi
    WHERE oi.order_id = o.id
)
WHERE EXISTS (
    SELECT 1 FROM order_items oi WHERE oi.order_id = o.id
);
