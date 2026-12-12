SELECT o.id AS narudzba, c.first_name, c.last_name, COUNT(oi.id_product) AS broj_stavki, 
	SUM(oi.quantity * p.price) AS ukupan_iznos
FROM orders o
JOIN customer c ON c.id = o.id_customer
JOIN order_items oi ON oi.id_order = o.id
JOIN product p ON p.id = oi.id_product
GROUP BY o.id, c.first_name, c.last_name
ORDER BY o.id;



SELECT p.id, p.name, p.category_name, SUM(oi.quantity) AS prodano
FROM product p
JOIN order_items oi ON oi.id_product = p.id
GROUP BY p.id, p.name, p.category_name
ORDER BY prodano DESC
LIMIT 5;



CREATE OR REPLACE FUNCTION smanji_stanje()
RETURNS TRIGGER AS $$
BEGIN
    UPDATE product
    SET available = available - NEW.quantity
    WHERE id = NEW.id_product AND available >= NEW.quantity;

    IF NOT FOUND THEN
        RAISE EXCEPTION 'Nedovoljno na stanju za proizvod %', NEW.id_product;
    END IF;

    RETURN NEW;
END;

$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_smanji_stanje
AFTER INSERT ON order_items
FOR EACH ROW
EXECUTE FUNCTION smanji_stanje();




CREATE OR REPLACE FUNCTION ukupno_potroseno(p_id_customer INTEGER)
RETURNS NUMERIC AS $$
    SELECT COALESCE(SUM(oi.quantity * p.price), 0)
    FROM orders o
    JOIN order_items oi ON oi.id_order = o.id
    JOIN product p ON p.id = oi.id_product
    WHERE o.id_customer = p_id_customer;
$$ LANGUAGE sql;

SELECT ukupno_potroseno(10);

CREATE INDEX idx_orders_date         ON orders(date_of_order);
CREATE INDEX idx_order_items_product ON order_items(id_product);

SELECT *
FROM orders
WHERE date_of_order >= DATE '2025-01-01'
  AND date_of_order <  DATE '2026-01-01';
  
EXPLAIN ANALYZE
SELECT *
FROM orders
WHERE date_of_order >= DATE '2025-01-01'
  AND date_of_order <  DATE '2026-01-01';

-- funkcija EXTRACT na stupcu sprječava korištenje indeksa pa baza računa godinu za svaki redak (Seq Scan), 
-- a raspon na stupcu koristi indeks i čita samo retke iz 2025.


SELECT p.name,
       COUNT(oi.id_product) AS broj_prodaja
FROM product p
LEFT JOIN order_items oi ON oi.id_product = p.id
GROUP BY p.id, p.name
ORDER BY broj_prodaja DESC;

EXPLAIN ANALYZE
SELECT p.name,
       COUNT(oi.id_product) AS broj_prodaja
FROM product p
LEFT JOIN order_items oi ON oi.id_product = p.id
GROUP BY p.id, p.name
ORDER BY broj_prodaja DESC;

-- stara verzija pretražuje order_items iznova za svaki proizvod,
-- a nova ga pročita samo jednom i usput izbroji prodaje po proizvodu.


