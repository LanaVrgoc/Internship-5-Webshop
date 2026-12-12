CREATE TYPE CATEGORY AS ENUM (
	'Elektronika',
	'Periferija',
	'Software',
	'Ostalo'
);

CREATE TYPE STATUS AS ENUM (
	'Obrada',
	'Poslano',
	'Dostavljeno',
	'Otkazano'
);

CREATE TABLE product (
	id SERIAL PRIMARY KEY,
	name VARCHAR(1000) NOT NULL,
	category_name CATEGORY NOT NULL,
	price NUMERIC(10,2) NOT NULL CHECK (price > 0),
	available INTEGER NOT NULL CHECK (available >= 0)
);

CREATE TABLE customer (
	id SERIAL PRIMARY KEY,
	first_name VARCHAR(1000) NOT NULL,
	last_name VARCHAR(1000) NOT NULL
);

CREATE TABLE orders (
	id SERIAL PRIMARY KEY,
	id_customer INTEGER NOT NULL REFERENCES customer(id),
	date_of_order DATE DEFAULT CURRENT_DATE,
	order_status STATUS NOT NULL DEFAULT 'Obrada'
);

CREATE TABLE order_items (
    id_order  INT NOT NULL REFERENCES orders(Id),
    id_product INT NOT NULL REFERENCES product(Id),
    quantity  INT NOT NULL CHECK (quantity > 0),
    PRIMARY KEY (id_order, id_product)
);


