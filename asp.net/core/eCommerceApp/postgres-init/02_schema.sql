-- Create the table if it does not exist
CREATE TABLE public."Users"
(
    "UserId" uuid NOT NULL,
    "UserName" character varying(50) COLLATE pg_catalog."default" NOT NULL,
    "Email" character varying(50) COLLATE pg_catalog."default" NOT NULL,
    "PasswordHash" character varying(255) COLLATE pg_catalog."default" NOT NULL,
    "Gender" character varying(15) COLLATE pg_catalog."default",
    CONSTRAINT "Users_pkey" PRIMARY KEY ("UserId")
);

-- Sample data for insertion
-- Test credentials:
-- john@email.com / John123!
-- jane@email.com / Jane123!
-- INSERT INTO public."Users" ("UserId", "Email", "UserName", "Gender", "Password")
-- VALUES 
-- ('c32f8b42-60e6-4c02-90a7-9143ab37189f', 'john@email.com', 'John Doe', 'Male', 'AQAAAAIAAYagAAAAEIV97aS/q8kt3hc71lIfX2WpHgWmOmaY/LkNwzCBZa0u5Ms8dhUioazr5fogDE5kdA='),
-- ('8ff22c7d-18c7-4ef0-a0ac-988ecb2ac7f5', 'jane@email.com', 'Jane Doe', 'Female', 'AQAAAAIAAYagAAAAEEUbAQnYl88HlweYoNHX5o1CmbZ9kXpj1XPy16k7Lo7vj92TMMHIALBswQgtGCD0iA==');