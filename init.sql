-- Initialize the lottery database
-- This script runs when the PostgreSQL container starts for the first time

-- Create the lotto_649 table if it doesn't exist
CREATE TABLE IF NOT EXISTS lotto_649 (
    sequence_number INTEGER PRIMARY KEY,
    draw_date TIMESTAMP WITH TIME ZONE NOT NULL,
    number1 INTEGER NOT NULL,
    number2 INTEGER NOT NULL,
    number3 INTEGER NOT NULL,
    number4 INTEGER NOT NULL,
    number5 INTEGER NOT NULL,
    number6 INTEGER NOT NULL
);

-- Create indexes for better performance
CREATE INDEX IF NOT EXISTS idx_lotto_649_draw_date ON lotto_649(draw_date);
CREATE INDEX IF NOT EXISTS idx_lotto_649_numbers ON lotto_649(number1, number2, number3, number4, number5, number6);

-- Create the winning_numbers table
CREATE TABLE IF NOT EXISTS winning_numbers (
    id SERIAL PRIMARY KEY,
    sequence_number INTEGER NOT NULL,
    draw_date TIMESTAMP WITH TIME ZONE NOT NULL,
    winning_numbers TEXT NOT NULL,
    covering_number TEXT NOT NULL,
    match_count INTEGER NOT NULL
);

-- Create indexes for the winning_numbers table
CREATE INDEX IF NOT EXISTS idx_winning_numbers_sequence ON winning_numbers(sequence_number);
CREATE INDEX IF NOT EXISTS idx_winning_numbers_draw_date ON winning_numbers(draw_date);
CREATE INDEX IF NOT EXISTS idx_winning_numbers_match_count ON winning_numbers(match_count);

-- Grant permissions
GRANT ALL PRIVILEGES ON DATABASE lottery TO lottery_user;
GRANT ALL PRIVILEGES ON ALL TABLES IN SCHEMA public TO lottery_user;
GRANT ALL PRIVILEGES ON ALL SEQUENCES IN SCHEMA public TO lottery_user;
