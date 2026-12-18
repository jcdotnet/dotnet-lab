-- Create the table if it does not exist
CREATE TABLE public."Users"
(
    "UserId" uuid NOT NULL DEFAULT gen_random_uuid(),
    "ExternalUserId" character varying(255) NOT NULL,
    "UserName" character varying(50) COLLATE pg_catalog."default" NOT NULL,
    "Email" character varying(255) NOT NULL,
    "Gender" character varying(15),
    CONSTRAINT "Users_pkey" PRIMARY KEY ("UserId"),
    CONSTRAINT "Users_ExternalUserId_key" UNIQUE ("ExternalUserId")
);


-- Sample data for insertion
INSERT INTO public."Users" ("ExternalUserId", "UserName", "Email", "Gender")
VALUES
    (
        '0d260ed8-84a3-40a0-b401-352b1ea7e6d7',
        'John Doe',
        'john@josecarlosroman.com',
        'Male'
    ),
    (
        '2be8701b-3330-4595-89ed-ef1948cc11ee',
        'Jane Doe',
        'jane@josecarlosroman.com',
        'Female'
    );