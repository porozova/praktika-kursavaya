--
-- PostgreSQL database dump
--

\restrict N8Svp4MPfNxBI8ZUabi3Apr2So5XmFr31X5d4L3Mxbx4WVndgRmUEFmaSgfLvdx

-- Dumped from database version 17.6
-- Dumped by pg_dump version 17.6

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

--
-- Name: app; Type: SCHEMA; Schema: -; Owner: app
--

CREATE SCHEMA app;


ALTER SCHEMA app OWNER TO app;

SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- Name: bailiffs; Type: TABLE; Schema: app; Owner: app
--

CREATE TABLE app.bailiffs (
    id integer NOT NULL,
    name character varying(100) NOT NULL,
    rank character varying(50),
    department character varying(100),
    is_active boolean DEFAULT true
);


ALTER TABLE app.bailiffs OWNER TO app;

--
-- Name: bailiffs_id_seq; Type: SEQUENCE; Schema: app; Owner: app
--

CREATE SEQUENCE app.bailiffs_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE app.bailiffs_id_seq OWNER TO app;

--
-- Name: bailiffs_id_seq; Type: SEQUENCE OWNED BY; Schema: app; Owner: app
--

ALTER SEQUENCE app.bailiffs_id_seq OWNED BY app.bailiffs.id;


--
-- Name: debtor_property; Type: TABLE; Schema: app; Owner: app
--

CREATE TABLE app.debtor_property (
    id integer NOT NULL,
    debtor_id integer NOT NULL,
    property_type character varying(100) NOT NULL,
    description text,
    estimated_value numeric(12,2),
    is_arrested boolean DEFAULT false
);


ALTER TABLE app.debtor_property OWNER TO app;

--
-- Name: debtor_property_id_seq; Type: SEQUENCE; Schema: app; Owner: app
--

CREATE SEQUENCE app.debtor_property_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE app.debtor_property_id_seq OWNER TO app;

--
-- Name: debtor_property_id_seq; Type: SEQUENCE OWNED BY; Schema: app; Owner: app
--

ALTER SEQUENCE app.debtor_property_id_seq OWNED BY app.debtor_property.id;


--
-- Name: debtors; Type: TABLE; Schema: app; Owner: app
--

CREATE TABLE app.debtors (
    id integer NOT NULL,
    full_name character varying(100) NOT NULL,
    passport character varying(20),
    address text,
    phone character varying(20),
    is_active boolean DEFAULT true
);


ALTER TABLE app.debtors OWNER TO app;

--
-- Name: debtors_id_seq; Type: SEQUENCE; Schema: app; Owner: app
--

CREATE SEQUENCE app.debtors_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE app.debtors_id_seq OWNER TO app;

--
-- Name: debtors_id_seq; Type: SEQUENCE OWNED BY; Schema: app; Owner: app
--

ALTER SEQUENCE app.debtors_id_seq OWNED BY app.debtors.id;


--
-- Name: enforcement_actions; Type: TABLE; Schema: app; Owner: app
--

CREATE TABLE app.enforcement_actions (
    id integer NOT NULL,
    case_id integer NOT NULL,
    action_date date NOT NULL,
    action_type character varying(100) NOT NULL,
    description text,
    result text
);


ALTER TABLE app.enforcement_actions OWNER TO app;

--
-- Name: enforcement_actions_id_seq; Type: SEQUENCE; Schema: app; Owner: app
--

CREATE SEQUENCE app.enforcement_actions_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE app.enforcement_actions_id_seq OWNER TO app;

--
-- Name: enforcement_actions_id_seq; Type: SEQUENCE OWNED BY; Schema: app; Owner: app
--

ALTER SEQUENCE app.enforcement_actions_id_seq OWNED BY app.enforcement_actions.id;


--
-- Name: enforcement_cases; Type: TABLE; Schema: app; Owner: app
--

CREATE TABLE app.enforcement_cases (
    id integer NOT NULL,
    debtor_id integer NOT NULL,
    bailiff_id integer NOT NULL,
    case_number character varying(50) NOT NULL,
    case_date date NOT NULL,
    debt_amount numeric(12,2) NOT NULL,
    status character varying(50) DEFAULT 'в работе'::character varying
);


ALTER TABLE app.enforcement_cases OWNER TO app;

--
-- Name: enforcement_cases_id_seq; Type: SEQUENCE; Schema: app; Owner: app
--

CREATE SEQUENCE app.enforcement_cases_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE app.enforcement_cases_id_seq OWNER TO app;

--
-- Name: enforcement_cases_id_seq; Type: SEQUENCE OWNED BY; Schema: app; Owner: app
--

ALTER SEQUENCE app.enforcement_cases_id_seq OWNED BY app.enforcement_cases.id;


--
-- Name: bailiffs id; Type: DEFAULT; Schema: app; Owner: app
--

ALTER TABLE ONLY app.bailiffs ALTER COLUMN id SET DEFAULT nextval('app.bailiffs_id_seq'::regclass);


--
-- Name: debtor_property id; Type: DEFAULT; Schema: app; Owner: app
--

ALTER TABLE ONLY app.debtor_property ALTER COLUMN id SET DEFAULT nextval('app.debtor_property_id_seq'::regclass);


--
-- Name: debtors id; Type: DEFAULT; Schema: app; Owner: app
--

ALTER TABLE ONLY app.debtors ALTER COLUMN id SET DEFAULT nextval('app.debtors_id_seq'::regclass);


--
-- Name: enforcement_actions id; Type: DEFAULT; Schema: app; Owner: app
--

ALTER TABLE ONLY app.enforcement_actions ALTER COLUMN id SET DEFAULT nextval('app.enforcement_actions_id_seq'::regclass);


--
-- Name: enforcement_cases id; Type: DEFAULT; Schema: app; Owner: app
--

ALTER TABLE ONLY app.enforcement_cases ALTER COLUMN id SET DEFAULT nextval('app.enforcement_cases_id_seq'::regclass);


--
-- Data for Name: bailiffs; Type: TABLE DATA; Schema: app; Owner: app
--

COPY app.bailiffs (id, name, rank, department, is_active) FROM stdin;
1	Иванов Сергей Петрович	Старший пристав	ОСП №1 Центрального района	t
2	Петрова Мария Ивановна	Пристав	ОСП №2 Ленинского района	t
3	Сидоров Алексей Владимирович	Заместитель начальника	ОСП №1 Центрального района	t
\.


--
-- Data for Name: debtor_property; Type: TABLE DATA; Schema: app; Owner: app
--

COPY app.debtor_property (id, debtor_id, property_type, description, estimated_value, is_arrested) FROM stdin;
1	1	Автомобиль	Toyota Camry 2018 г.в.	1200000.00	t
2	1	Недвижимость	Квартира 54 кв.м.	8500000.00	f
3	2	Автомобиль	Kia Rio 2020 г.в.	900000.00	t
4	3	Земельный участок	Участок 10 соток	1500000.00	t
5	4	Банковский счет	Сбербанк рублевый счет	150000.00	t
\.


--
-- Data for Name: debtors; Type: TABLE DATA; Schema: app; Owner: app
--

COPY app.debtors (id, full_name, passport, address, phone, is_active) FROM stdin;
1	Козлов Дмитрий Николаевич	4510 123456	г. Москва, ул. Ленина, д. 15, кв. 34	+79161112233	t
2	Васнецова Елена Сергеевна	4510 654321	г. Москва, пр. Мира, д. 42, кв. 12	+79162223344	t
3	Николаев Андрей Петрович	4510 789012	г. Москва, ул. Гагарина, д. 8, кв. 67	+79163334455	t
4	Смирнова Ольга Викторовна	4510 345678	г. Москва, б-р Рождественский, д. 25, кв. 89	+79164445566	t
\.


--
-- Data for Name: enforcement_actions; Type: TABLE DATA; Schema: app; Owner: app
--

COPY app.enforcement_actions (id, case_id, action_date, action_type, description, result) FROM stdin;
1	1	2024-01-20	Арест имущества	Наложение ареста на автомобиль Toyota Camry	Имущество арестовано
2	1	2024-02-01	Оценка имущества	Проведение оценки стоимости автомобиля	Определена стоимость 1 200 000 руб.
3	2	2024-01-25	Арест счета	Блокировка банковских счетов	Счета заблокированы
4	3	2024-02-05	Реализация имущества	Продажа земельного участка с торгов	Долг погашен полностью
5	4	2024-02-15	Удержание зарплаты	Направление постановления работодателю	Удерживается 50% от зарплаты
\.


--
-- Data for Name: enforcement_cases; Type: TABLE DATA; Schema: app; Owner: app
--

COPY app.enforcement_cases (id, debtor_id, bailiff_id, case_number, case_date, debt_amount, status) FROM stdin;
1	1	1	12345/2024	2024-01-15	150000.00	в работе
2	2	2	12346/2024	2024-01-20	75000.00	в работе
4	4	2	12348/2024	2024-02-10	50000.00	в работе
3	3	1	12347/2024	2024-02-01	250000.00	исполнено
\.


--
-- Name: bailiffs_id_seq; Type: SEQUENCE SET; Schema: app; Owner: app
--

SELECT pg_catalog.setval('app.bailiffs_id_seq', 3, true);


--
-- Name: debtor_property_id_seq; Type: SEQUENCE SET; Schema: app; Owner: app
--

SELECT pg_catalog.setval('app.debtor_property_id_seq', 5, true);


--
-- Name: debtors_id_seq; Type: SEQUENCE SET; Schema: app; Owner: app
--

SELECT pg_catalog.setval('app.debtors_id_seq', 4, true);


--
-- Name: enforcement_actions_id_seq; Type: SEQUENCE SET; Schema: app; Owner: app
--

SELECT pg_catalog.setval('app.enforcement_actions_id_seq', 5, true);


--
-- Name: enforcement_cases_id_seq; Type: SEQUENCE SET; Schema: app; Owner: app
--

SELECT pg_catalog.setval('app.enforcement_cases_id_seq', 4, true);


--
-- Name: bailiffs bailiffs_pkey; Type: CONSTRAINT; Schema: app; Owner: app
--

ALTER TABLE ONLY app.bailiffs
    ADD CONSTRAINT bailiffs_pkey PRIMARY KEY (id);


--
-- Name: debtor_property debtor_property_pkey; Type: CONSTRAINT; Schema: app; Owner: app
--

ALTER TABLE ONLY app.debtor_property
    ADD CONSTRAINT debtor_property_pkey PRIMARY KEY (id);


--
-- Name: debtors debtors_pkey; Type: CONSTRAINT; Schema: app; Owner: app
--

ALTER TABLE ONLY app.debtors
    ADD CONSTRAINT debtors_pkey PRIMARY KEY (id);


--
-- Name: enforcement_actions enforcement_actions_pkey; Type: CONSTRAINT; Schema: app; Owner: app
--

ALTER TABLE ONLY app.enforcement_actions
    ADD CONSTRAINT enforcement_actions_pkey PRIMARY KEY (id);


--
-- Name: enforcement_cases enforcement_cases_pkey; Type: CONSTRAINT; Schema: app; Owner: app
--

ALTER TABLE ONLY app.enforcement_cases
    ADD CONSTRAINT enforcement_cases_pkey PRIMARY KEY (id);


--
-- Name: debtor_property debtor_property_debtor_id_fkey; Type: FK CONSTRAINT; Schema: app; Owner: app
--

ALTER TABLE ONLY app.debtor_property
    ADD CONSTRAINT debtor_property_debtor_id_fkey FOREIGN KEY (debtor_id) REFERENCES app.debtors(id) ON DELETE CASCADE;


--
-- Name: enforcement_actions enforcement_actions_case_id_fkey; Type: FK CONSTRAINT; Schema: app; Owner: app
--

ALTER TABLE ONLY app.enforcement_actions
    ADD CONSTRAINT enforcement_actions_case_id_fkey FOREIGN KEY (case_id) REFERENCES app.enforcement_cases(id) ON DELETE CASCADE;


--
-- Name: enforcement_cases enforcement_cases_bailiff_id_fkey; Type: FK CONSTRAINT; Schema: app; Owner: app
--

ALTER TABLE ONLY app.enforcement_cases
    ADD CONSTRAINT enforcement_cases_bailiff_id_fkey FOREIGN KEY (bailiff_id) REFERENCES app.bailiffs(id) ON DELETE CASCADE;


--
-- Name: enforcement_cases enforcement_cases_debtor_id_fkey; Type: FK CONSTRAINT; Schema: app; Owner: app
--

ALTER TABLE ONLY app.enforcement_cases
    ADD CONSTRAINT enforcement_cases_debtor_id_fkey FOREIGN KEY (debtor_id) REFERENCES app.debtors(id) ON DELETE CASCADE;


--
-- PostgreSQL database dump complete
--

\unrestrict N8Svp4MPfNxBI8ZUabi3Apr2So5XmFr31X5d4L3Mxbx4WVndgRmUEFmaSgfLvdx

