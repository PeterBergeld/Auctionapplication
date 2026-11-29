-- Safe to run repeatedly. Existing rows are retained; ALTERs add missing features.
CREATE DATABASE IF NOT EXISTS simple_auctions CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE simple_auctions;

CREATE TABLE IF NOT EXISTS users (
    id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(50) NULL UNIQUE,
    email VARCHAR(254) NOT NULL UNIQUE,
    password_hash VARCHAR(512) NOT NULL,
    is_admin BOOLEAN NOT NULL DEFAULT FALSE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS auctions (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(200) NOT NULL,
    description TEXT NOT NULL DEFAULT '',
    category VARCHAR(100) NOT NULL DEFAULT 'Övrigt',
    start_price DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    start_time DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) COMMENT 'UTC',
    end_time DATETIME(6) NOT NULL COMMENT 'UTC',
    status VARCHAR(20) NOT NULL DEFAULT 'active',
    seller_id INT NOT NULL,
    FOREIGN KEY (seller_id) REFERENCES users(id),
    INDEX auction_listing (status, start_time, end_time, category)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS bids (
    id INT AUTO_INCREMENT PRIMARY KEY,
    amount DECIMAL(12,2) NOT NULL,
    time DATETIME(6) NOT NULL COMMENT 'UTC',
    buyer_id INT NOT NULL,
    auction_id INT NOT NULL,
    FOREIGN KEY (buyer_id) REFERENCES users(id),
    FOREIGN KEY (auction_id) REFERENCES auctions(id),
    INDEX auction_amount (auction_id, amount)
) ENGINE=InnoDB;

-- Upgrade databases initialized by the earlier version without dropping data.
DELIMITER //
CREATE PROCEDURE add_missing_auction_columns()
BEGIN
    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_schema=DATABASE() AND table_name='users' AND column_name='username') THEN
        ALTER TABLE users ADD COLUMN username VARCHAR(50) NULL UNIQUE AFTER id;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_schema=DATABASE() AND table_name='users' AND column_name='is_admin') THEN
        ALTER TABLE users ADD COLUMN is_admin BOOLEAN NOT NULL DEFAULT FALSE;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_schema=DATABASE() AND table_name='auctions' AND column_name='description') THEN
        ALTER TABLE auctions ADD COLUMN description TEXT NOT NULL DEFAULT '' AFTER name;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_schema=DATABASE() AND table_name='auctions' AND column_name='category') THEN
        ALTER TABLE auctions ADD COLUMN category VARCHAR(100) NOT NULL DEFAULT 'Övrigt' AFTER description;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_schema=DATABASE() AND table_name='auctions' AND column_name='start_price') THEN
        ALTER TABLE auctions ADD COLUMN start_price DECIMAL(12,2) NOT NULL DEFAULT 0.00 AFTER category;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_schema=DATABASE() AND table_name='auctions' AND column_name='start_time') THEN
        ALTER TABLE auctions ADD COLUMN start_time DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) AFTER start_price;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM information_schema.columns WHERE table_schema=DATABASE() AND table_name='auctions' AND column_name='status') THEN
        ALTER TABLE auctions ADD COLUMN status VARCHAR(20) NOT NULL DEFAULT 'active' AFTER end_time;
    END IF;
END//
CALL add_missing_auction_columns()//
DROP PROCEDURE add_missing_auction_columns//
DELIMITER ;
