-- Create schemas
CREATE SCHEMA inventory;
CREATE SCHEMA sales;
CREATE SCHEMA hr;
CREATE SCHEMA audit;

-- Create hr.employees first (it's referenced by other tables)
CREATE TABLE hr.employees (
    employee_id SERIAL PRIMARY KEY,
    employee_code VARCHAR(50) NOT NULL UNIQUE,
    first_name VARCHAR(100) NOT NULL,
    last_name VARCHAR(100) NOT NULL,
    email VARCHAR(100) NOT NULL UNIQUE,
    phone VARCHAR(50),
    hire_date DATE NOT NULL,
    department VARCHAR(50),
    position VARCHAR(50),
    manager_id INTEGER,
    salary DECIMAL(10,2) CHECK (salary >= 0),
    is_active BOOLEAN DEFAULT true,
    address TEXT,
    date_of_birth DATE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (manager_id) REFERENCES hr.employees(employee_id)
);

-- Create inventory.categories (self-referencing)
CREATE TABLE inventory.categories (
    category_id SERIAL PRIMARY KEY,
    parent_category_id INTEGER,
    category_name VARCHAR(100) NOT NULL UNIQUE,
    description TEXT,
    is_active BOOLEAN DEFAULT true,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    metadata TEXT,
    FOREIGN KEY (parent_category_id) REFERENCES inventory.categories(category_id) ON DELETE SET NULL
);

-- Create inventory.products (references categories)
CREATE TABLE inventory.products (
    product_id SERIAL PRIMARY KEY,
    product_code VARCHAR(50) NOT NULL UNIQUE,
    product_name VARCHAR(200) NOT NULL,
    description TEXT,
    category_id INTEGER,
    unit_price DECIMAL(10,2) NOT NULL CHECK (unit_price >= 0),
    cost_price DECIMAL(10,2) NOT NULL CHECK (cost_price >= 0),
    weight_kg DECIMAL(8,3),
    dimensions TEXT,
    reorder_level INTEGER DEFAULT 10,
    target_stock INTEGER DEFAULT 100,
    is_discontinued BOOLEAN DEFAULT false,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (category_id) REFERENCES inventory.categories(category_id) ON DELETE SET NULL
);

-- Create inventory.suppliers
CREATE TABLE inventory.suppliers (
    supplier_id SERIAL PRIMARY KEY,
    supplier_code VARCHAR(50) NOT NULL UNIQUE,
    supplier_name VARCHAR(200) NOT NULL,
    contact_person VARCHAR(100),
    email VARCHAR(100),
    phone VARCHAR(50),
    address TEXT,
    payment_terms VARCHAR(100),
    is_active BOOLEAN DEFAULT true,
    rating SMALLINT CHECK (rating >= 1 AND rating <= 5),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Create inventory.warehouses (references employees)
CREATE TABLE inventory.warehouses (
    warehouse_id SERIAL PRIMARY KEY,
    warehouse_code VARCHAR(20) NOT NULL UNIQUE,
    warehouse_name VARCHAR(100) NOT NULL,
    location VARCHAR(200),
    address TEXT,
    capacity_sqft INTEGER,
    is_active BOOLEAN DEFAULT true,
    manager_id INTEGER,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (manager_id) REFERENCES hr.employees(employee_id)
);

-- Create inventory.stock_items (references products and warehouses)
CREATE TABLE inventory.stock_items (
    stock_item_id SERIAL PRIMARY KEY,
    product_id INTEGER NOT NULL,
    warehouse_id INTEGER NOT NULL,
    quantity INTEGER NOT NULL DEFAULT 0 CHECK (quantity >= 0),
    reserved_quantity INTEGER NOT NULL DEFAULT 0 CHECK (reserved_quantity >= 0),
    aisle VARCHAR(20),
    shelf VARCHAR(20),
    bin VARCHAR(20),
    last_restocked TIMESTAMP,
    expiry_date DATE,
    batch_number VARCHAR(50),
    CONSTRAINT stock_quantity_check CHECK (reserved_quantity <= quantity),
    UNIQUE(product_id, warehouse_id),
    FOREIGN KEY (product_id) REFERENCES inventory.products(product_id) ON DELETE CASCADE,
    FOREIGN KEY (warehouse_id) REFERENCES inventory.warehouses(warehouse_id) ON DELETE CASCADE
);

-- Create inventory.purchase_orders (references suppliers)
CREATE TABLE inventory.purchase_orders (
    po_id SERIAL PRIMARY KEY,
    po_number VARCHAR(50) NOT NULL UNIQUE,
    supplier_id INTEGER NOT NULL,
    order_date DATE NOT NULL DEFAULT CURRENT_DATE,
    expected_delivery_date DATE,
    status VARCHAR(20) NOT NULL CHECK (status IN ('PENDING', 'APPROVED', 'RECEIVED', 'CANCELLED', 'PARTIAL')),
    total_amount DECIMAL(12,2) NOT NULL DEFAULT 0 CHECK (total_amount >= 0),
    tax_amount DECIMAL(10,2) DEFAULT 0,
    discount_amount DECIMAL(10,2) DEFAULT 0,
    final_amount DECIMAL(12,2) DEFAULT 0,
    notes TEXT,
    created_by INTEGER,
    approved_by INTEGER,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (supplier_id) REFERENCES inventory.suppliers(supplier_id),
    FOREIGN KEY (created_by) REFERENCES hr.employees(employee_id),
    FOREIGN KEY (approved_by) REFERENCES hr.employees(employee_id)
);

-- Create inventory.purchase_order_items (references purchase_orders and products)
CREATE TABLE inventory.purchase_order_items (
    po_item_id SERIAL PRIMARY KEY,
    po_id INTEGER NOT NULL,
    product_id INTEGER NOT NULL,
    quantity INTEGER NOT NULL CHECK (quantity > 0),
    unit_price DECIMAL(10,2) NOT NULL CHECK (unit_price >= 0),
    received_quantity INTEGER DEFAULT 0 CHECK (received_quantity >= 0),
    line_total DECIMAL(12,2) DEFAULT 0,
    notes TEXT,
    CONSTRAINT received_qty_check CHECK (received_quantity <= quantity),
    FOREIGN KEY (po_id) REFERENCES inventory.purchase_orders(po_id) ON DELETE CASCADE,
    FOREIGN KEY (product_id) REFERENCES inventory.products(product_id)
);

-- Create sales.customers
CREATE TABLE sales.customers (
    customer_id SERIAL PRIMARY KEY,
    customer_code VARCHAR(50) NOT NULL UNIQUE,
    customer_name VARCHAR(200) NOT NULL,
    customer_type VARCHAR(20) CHECK (customer_type IN ('INDIVIDUAL', 'BUSINESS', 'GOVERNMENT')),
    email VARCHAR(100),
    phone VARCHAR(50),
    billing_address TEXT,
    shipping_address TEXT,
    credit_limit DECIMAL(12,2) DEFAULT 0,
    is_active BOOLEAN DEFAULT true,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Create sales.sales_orders (references customers)
CREATE TABLE sales.sales_orders (
    order_id SERIAL PRIMARY KEY,
    order_number VARCHAR(50) NOT NULL UNIQUE,
    customer_id INTEGER NOT NULL,
    order_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    required_date DATE,
    shipped_date TIMESTAMP,
    status VARCHAR(20) NOT NULL CHECK (status IN ('PENDING', 'CONFIRMED', 'PROCESSING', 'SHIPPED', 'DELIVERED', 'CANCELLED')),
    order_type VARCHAR(20) DEFAULT 'STANDARD' CHECK (order_type IN ('STANDARD', 'RUSH', 'BACKORDER')),
    total_amount DECIMAL(12,2) NOT NULL DEFAULT 0 CHECK (total_amount >= 0),
    tax_amount DECIMAL(10,2) DEFAULT 0,
    discount_amount DECIMAL(10,2) DEFAULT 0,
    final_amount DECIMAL(12,2) DEFAULT 0,
    shipping_cost DECIMAL(8,2) DEFAULT 0,
    notes TEXT,
    sales_person_id INTEGER,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (customer_id) REFERENCES sales.customers(customer_id),
    FOREIGN KEY (sales_person_id) REFERENCES hr.employees(employee_id)
);

-- Create sales.order_items (references sales_orders and products)
CREATE TABLE sales.order_items (
    order_item_id SERIAL PRIMARY KEY,
    order_id INTEGER NOT NULL,
    product_id INTEGER NOT NULL,
    quantity INTEGER NOT NULL CHECK (quantity > 0),
    unit_price DECIMAL(10,2) NOT NULL CHECK (unit_price >= 0),
    discount_percent DECIMAL(5,2) DEFAULT 0 CHECK (discount_percent >= 0 AND discount_percent <= 100),
    line_total DECIMAL(12,2) DEFAULT 0,
    allocated_quantity INTEGER DEFAULT 0 CHECK (allocated_quantity >= 0),
    CONSTRAINT allocated_qty_check CHECK (allocated_quantity <= quantity),
    FOREIGN KEY (order_id) REFERENCES sales.sales_orders(order_id) ON DELETE CASCADE,
    FOREIGN KEY (product_id) REFERENCES inventory.products(product_id)
);

-- Create sales.invoices (references sales_orders)
CREATE TABLE sales.invoices (
    invoice_id SERIAL PRIMARY KEY,
    invoice_number VARCHAR(50) NOT NULL UNIQUE,
    order_id INTEGER NOT NULL,
    invoice_date DATE NOT NULL DEFAULT CURRENT_DATE,
    due_date DATE NOT NULL DEFAULT CURRENT_DATE + 30,
    total_amount DECIMAL(12,2) NOT NULL CHECK (total_amount >= 0),
    amount_paid DECIMAL(12,2) DEFAULT 0 CHECK (amount_paid >= 0),
    payment_status VARCHAR(20) DEFAULT 'PENDING' CHECK (payment_status IN ('PENDING', 'PARTIAL', 'PAID', 'OVERDUE')),
    payment_method VARCHAR(30),
    payment_date TIMESTAMP,
    notes TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT amount_paid_check CHECK (amount_paid <= total_amount),
    FOREIGN KEY (order_id) REFERENCES sales.sales_orders(order_id)
);

-- Create audit tables (references products and employees)
CREATE TABLE audit.change_log (
    log_id BIGSERIAL PRIMARY KEY,
    table_name VARCHAR(100) NOT NULL,
    record_id INTEGER NOT NULL,
    operation VARCHAR(10) NOT NULL CHECK (operation IN ('INSERT', 'UPDATE', 'DELETE')),
    old_values TEXT,
    new_values TEXT,
    changed_by INTEGER,
    changed_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    ip_address VARCHAR(45),
    user_agent TEXT,
    FOREIGN KEY (changed_by) REFERENCES hr.employees(employee_id)
);

CREATE TABLE audit.price_history (
    history_id BIGSERIAL PRIMARY KEY,
    product_id INTEGER NOT NULL,
    old_price DECIMAL(10,2),
    new_price DECIMAL(10,2),
    change_reason VARCHAR(200),
    changed_by INTEGER,
    changed_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (product_id) REFERENCES inventory.products(product_id) ON DELETE CASCADE,
    FOREIGN KEY (changed_by) REFERENCES hr.employees(employee_id)
);

-- Create indexes
CREATE INDEX idx_products_category ON inventory.products(category_id);
CREATE INDEX idx_stock_items_product ON inventory.stock_items(product_id);
CREATE INDEX idx_stock_items_warehouse ON inventory.stock_items(warehouse_id);
CREATE INDEX idx_purchase_orders_supplier ON inventory.purchase_orders(supplier_id);
CREATE INDEX idx_sales_orders_customer ON sales.sales_orders(customer_id);
CREATE INDEX idx_order_items_order ON sales.order_items(order_id);
CREATE INDEX idx_order_items_product ON sales.order_items(product_id);
CREATE INDEX idx_products_price ON inventory.products(unit_price);
CREATE INDEX idx_stock_quantities ON inventory.stock_items(warehouse_id, quantity);
CREATE INDEX idx_orders_date ON sales.sales_orders(order_date, status);
CREATE INDEX idx_invoices_status ON sales.invoices(payment_status, due_date);
CREATE INDEX idx_active_customers ON sales.customers(customer_id);

-- Create function for updating timestamps
CREATE OR REPLACE FUNCTION update_updated_at_column()
RETURNS TRIGGER AS $$
BEGIN
    NEW.updated_at = CURRENT_TIMESTAMP;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

-- Create triggers
CREATE TRIGGER update_products_updated_at 
    BEFORE UPDATE ON inventory.products 
    FOR EACH ROW EXECUTE PROCEDURE update_updated_at_column();

CREATE TRIGGER update_categories_updated_at 
    BEFORE UPDATE ON inventory.categories 
    FOR EACH ROW EXECUTE PROCEDURE update_updated_at_column();

CREATE TRIGGER update_sales_orders_updated_at 
    BEFORE UPDATE ON sales.sales_orders 
    FOR EACH ROW EXECUTE PROCEDURE update_updated_at_column();

CREATE TRIGGER update_customers_updated_at 
    BEFORE UPDATE ON sales.customers 
    FOR EACH ROW EXECUTE PROCEDURE update_updated_at_column();

CREATE TRIGGER update_employees_updated_at 
    BEFORE UPDATE ON hr.employees 
    FOR EACH ROW EXECUTE PROCEDURE update_updated_at_column();

-- Insert sample data
INSERT INTO inventory.categories (parent_category_id, category_name, description) VALUES
(NULL, 'Electronics', 'Electronic devices and components'),
(NULL, 'Office Supplies', 'Office and stationery items'),
(NULL, 'Furniture', 'Office and home furniture'),
(1, 'Computers', 'Desktops, laptops, and accessories'),
(1, 'Mobile Devices', 'Smartphones and tablets'),
(2, 'Writing Instruments', 'Pens, pencils, markers'),
(2, 'Paper Products', 'Paper, notebooks, printers');

INSERT INTO inventory.suppliers (supplier_code, supplier_name, contact_person, email, rating) VALUES
('SUP001', 'Tech Components Inc.', 'John Smith', 'john@techcomponents.com', 5),
('SUP002', 'Office World Ltd.', 'Sarah Johnson', 'sarah@officeworld.com', 4),
('SUP003', 'Furniture Express', 'Mike Wilson', 'mike@furniture-express.com', 4);

INSERT INTO hr.employees (employee_code, first_name, last_name, email, hire_date, department, position) VALUES
('EMP001', 'Alice', 'Johnson', 'alice@company.com', '2020-01-15', 'Sales', 'Sales Manager'),
('EMP002', 'Bob', 'Williams', 'bob@company.com', '2021-03-20', 'Warehouse', 'Warehouse Manager'),
('EMP003', 'Charlie', 'Brown', 'charlie@company.com', '2022-06-10', 'Procurement', 'Procurement Officer');

UPDATE hr.employees SET manager_id = 1 WHERE employee_id = 2;
UPDATE hr.employees SET manager_id = 1 WHERE employee_id = 3;

INSERT INTO inventory.products (product_code, product_name, description, category_id, unit_price, cost_price) VALUES
('PROD001', 'Laptop Pro 15', 'High-performance laptop', 4, 1299.99, 899.99),
('PROD002', 'Wireless Mouse', 'Ergonomic wireless mouse', 4, 29.99, 12.50),
('PROD003', 'Office Chair', 'Ergonomic office chair', 3, 249.99, 150.00),
('PROD004', 'Ballpoint Pens (Pack of 10)', 'Smooth writing pens', 6, 9.99, 3.50),
('PROD005', 'Smartphone X', 'Latest smartphone model', 5, 899.99, 650.00);

INSERT INTO inventory.warehouses (warehouse_code, warehouse_name, location, manager_id) VALUES
('WH001', 'Main Warehouse', '123 Industrial Blvd, City', 2),
('WH002', 'West Side Warehouse', '456 Commerce St, West City', 2);

INSERT INTO inventory.stock_items (product_id, warehouse_id, quantity, reserved_quantity) VALUES
(1, 1, 50, 5),
(1, 2, 25, 0),
(2, 1, 200, 20),
(3, 1, 30, 2),
(4, 1, 500, 50),
(5, 2, 75, 10);

INSERT INTO sales.customers (customer_code, customer_name, customer_type, email, credit_limit) VALUES
('CUST001', 'ABC Corporation', 'BUSINESS', 'purchasing@abccorp.com', 50000.00),
('CUST002', 'John Doe', 'INDIVIDUAL', 'john.doe@email.com', 5000.00),
('CUST003', 'City Government', 'GOVERNMENT', 'procurement@city.gov', 100000.00);