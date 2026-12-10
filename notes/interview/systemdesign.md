# **Transflower TAP – System Design Roadmap**

## **From Programming Fundamentals to Distributed Systems Engineering**

TAP Learning Roadmap

Interview Preparation + Practical Engineering

**Target audience:** Final-year engineering students preparing for software development interviews and real-world software engineering responsibilities.

**Mentor's objective:** Help students understand how to design software systems, make architectural decisions, identify trade-offs, and build applications that can scale, perform reliably and solve business problems.

### **1. The learning philosophy**

Dear Students,

When you start your software development journey, you generally learn how to write programs, create classes, connect databases and develop APIs.

But professional software engineering requires something more.

You must learn how to think about an entire system.

Consider an e-commerce application:

- How will 10 customers use it?
- What happens when 10,000 customers use it?
- What happens when 1 million customers access it?
- What happens when the database becomes unavailable?
- How do we prevent duplicate payments?
- How do we process thousands of orders?
- How do we monitor failures in production?

These are system design questions.

**A programmer writes code. A software engineer understands the system in which that code operates.**

## **2. System Design – 10 learning modules**

The following roadmap follows the 10 sections in the reference image, adapted into a progressive learning journey for TAP students.

## **Roadmap overview**

1. **01. System Design Foundations**

   Understand requirements, scalability, availability, reliability and trade-offs.
2. **02. Networking and APIs**

   Understand how applications communicate over networks.
3. **03. Traffic Management and Delivery**

   Understand how requests reach application servers.
4. **04. Databases and Storage**

   Understand how application data is modelled, stored and retrieved.
5. **05. Caching**

   Improve application performance through intelligent data access.
6. **06. Distributed Systems**

   Understand communication, consistency and coordination across services.
7. **07. Messaging and Asynchronous Processing**

   Build event-driven applications and background processing workflows.
8. **08. Architecture Patterns**

   Understand architectural styles and reusable design solutions.
9. **09. Reliability and Production Engineering**

   Prepare applications for deployment, monitoring and failures.
10. **10. Classic System Design Problems**

    Apply everything to practical software engineering scenarios.

## **Module 01 – System Design Foundations**

[How to Prepare for a System Design Interview? - Complete Guide in 2026](https://images.openai.com/static-rsc-4/1UTjM729hWJCyBRin90Awti4wU2b0x68qdVBW_aDgfZe-Hg-RxrKMRrMTiOqdTvKHTNUxwaapByy7I80jR4DfUSUTvizGGURuo4q6w9SNxGIemPr3u1zpJ9B2ZU0yhqoHFsF8RQt2p_GCnFOld435LTA71vu1UnR-97wLB2lczM?purpose=inline)

[skillora.ai](https://skillora.ai/blog/how-to-prepare-for-a-system-design-interview?utm_source=chatgpt.com)

**Objective:** Develop the ability to understand a business problem before designing a technical solution.

| Concepts              | What students should learn                        |
| --------------------- | ------------------------------------------------- |
| Scalability           | Vertical and horizontal scaling                   |
| Availability          | Keeping applications accessible                   |
| Reliability           | Consistent and correct operation                  |
| Latency vs Throughput | Response time vs requests processed               |
| CAP Theorem           | Consistency, availability and partition tolerance |
| PACELC                | Trade-offs during and outside partitions          |
| Estimation            | Back-of-the-envelope calculations                 |
| Requirements          | Functional and non-functional requirements        |

**Practical exercise:**

Design a student registration application.

- 100 students register.
- 10,000 students register.
- 1 lakh students register simultaneously.

Discuss what changes in the architecture.

**Interview questions:**

1. What is scalability?
2. What is the difference between availability and reliability?
3. What is latency?
4. Explain the CAP theorem.
5. What are functional and non-functional requirements?

## **Module 02 – Networking and APIs**

[Spring Boot 101: An Introduction to Building Web Applications | by Kalpa D. Fernando | LinkIT | Medium](https://images.openai.com/static-rsc-4/nx-tJ7oL-0Z2eTi_OZzgZWSIej83M7yyax1DUR9Gt-k61o45Gv0tlmtdznIarja0YcK9DKavoMl3GzHmCY4GH9SgIkkNmPrTQ946qV_9fB3E3qV_9k2-Wfs-WSdD80rWtI7kXp4jTqqkJh475GauuN1El4khZS0xj0X4nVLLdCk?purpose=inline)

[medium.com](https://medium.com/linkit-intecs/spring-boot-101-an-introduction-to-building-web-applications-6f4f4838ce9a?utm_source=chatgpt.com)

**Objective:** Understand how frontend applications communicate with backend services.

| Concepts           | Practical learning               |
| ------------------ | -------------------------------- |
| DNS                | Domain name resolution           |
| TCP / UDP          | Network communication            |
| HTTP / HTTPS       | Request-response communication   |
| TLS                | Secure communication             |
| REST APIs          | Build HTTP endpoints             |
| GraphQL            | Query-based APIs                 |
| gRPC               | Service-to-service communication |
| API Gateway        | Central API entry point          |
| WebSockets         | Real-time communication          |
| SSE / Long Polling | Server-to-client updates         |
| Authentication     | JWT, OAuth, sessions             |
| Authorization      | Role and permission checks       |

**Practical lab:**

Build a Customer Management API using ASP.NET Core Web API or FastAPI.

Implement:

- Register customer
- Retrieve customer
- Update customer
- Delete customer
- Authentication
- Role-based authorization

**Interview questions:**

1. What happens when you enter a URL in a browser?
2. What is the difference between HTTP and HTTPS?
3. What is REST?
4. What is JWT?
5. What is the difference between authentication and authorization?

## **Module 03 – Traffic Management and Delivery**

[CDN Design & Architecture](https://images.openai.com/static-rsc-4/bT0t9SvjBNa35HKfkP-ugMaFNIaJa8bCrH5d4u7V3KkfShT-I4aguFTHkeydeFB2tlq2arEVLKU36d_nOPVb-36aqrCjvvM-IyT-fndIDQJJh2-1VJWH_JA3TyckiTf6wrfdvxV0cmPyWz6Q6Txh4UUF0iRnfcq_HK1A7pcKfKY?purpose=inline)

[linkedin.com](https://www.linkedin.com/pulse/cdn-design-architecture-hichem-azouz-ga3qf?utm_source=chatgpt.com)

**Objective:** Understand how applications handle incoming traffic.

| Concepts           | Practical learning             |
| ------------------ | ------------------------------ |
| Load Balancing     | Distribute incoming requests   |
| Layer 4 vs Layer 7 | Network vs application routing |
| Reverse Proxy      | Nginx / IIS                    |
| CDN                | Content delivery               |
| Edge Computing     | Processing near users          |
| Rate Limiting      | Restrict excessive requests    |
| Consistent Hashing | Distribute data and traffic    |

**Practical lab:**

Deploy two instances of a web API and place a load balancer in front of them.

Simulate multiple requests and observe traffic distribution.

**Interview questions:**

1. Why do we need a load balancer?
2. What is a reverse proxy?
3. What is the difference between a proxy and reverse proxy?
4. What is rate limiting?
5. What is a CDN?

## **Module 04 – Databases and Storage**

[Understanding Relational vs. Non-relational Databases | TechSpot](https://images.openai.com/static-rsc-4/9vMbDd0QyOxe4LHKOMjxb33x-_rG3M5DwJoO5rYY33CNIAOJx3UPaPALyJioBuLlm-sxGhpHgtQfq8BBXRIjKAyELKWCfkZxGiZCHsfAIFvYJ9BzLHYhKv71wXUdsiuTWLx6q2rDvF845nWXwxRAxlMkJ8y6cuJKBDeHJO5Qnwo?purpose=inline)

[techspot.com](https://www.techspot.com/article/2873-relational-vs-non-relational-databases/?utm_source=chatgpt.com)

**Objective:** Understand data modelling and database architecture.

| Concepts       | Practical learning                      |
| -------------- | --------------------------------------- |
| SQL vs NoSQL   | Relational and non-relational databases |
| Data Modelling | Entities and relationships              |
| Indexing       | Improve query performance               |
| Replication    | Maintain multiple copies                |
| Sharding       | Partition large datasets                |
| Transactions   | ACID properties                         |
| Isolation      | Concurrent transaction behaviour        |
| Object Storage | Images, documents and videos            |

**Practical lab:**

Design an e-commerce database.

Entities:

- Customers
- Products
- Categories
- Shopping Carts
- Orders
- Order Items
- Payments
- Shipments

Implement database relationships, indexes, transactions and appropriate constraints.

**Interview questions:**

1. SQL vs NoSQL?
2. What is database normalization?
3. What is an index?
4. What is database replication?
5. What is sharding?
6. Explain ACID properties.

## **Module 05 – Caching**

[Redis Caching Strategies for High-Performance Applications | by Bakti Pratama | Medium](https://images.openai.com/static-rsc-4/7wK6iU1ZFOu-k6J5AdDskr7LyaD7uF8UtGxgwLPK05DDhfmOzseM55bWc2bsAJ9em05SwpEX2eKSDnb_x00ci8INM8_dThK8wrS5bk31LcaOmoPfSQ47vOLnPGVARoaAki4J7hhI67M9pYnuqRJuVjx2sYpMrFp7n3_EeCK2iSc?purpose=inline)

[baktiayp.medium.com](https://baktiayp.medium.com/redis-caching-strategies-for-high-performance-applications-01de386e6e43?utm_source=chatgpt.com)

**Objective:** Understand how to improve application response time and reduce database load.

| Concepts          | Practical learning                 |
| ----------------- | ---------------------------------- |
| Cache Placement   | Client, CDN, application, database |
| Cache Aside       | Load data on demand                |
| Read Through      | Cache loads data                   |
| Write Through     | Update cache and data store        |
| Write Back        | Update cache before persistence    |
| Eviction          | LRU and LFU                        |
| TTL               | Time-to-live                       |
| Invalidation      | Managing stale data                |
| Redis / Memcached | Distributed caching                |

**Practical lab:**

Implement Product Catalogue API with Redis caching.

Compare:

- API without cache.
- API with cache.
- Cache hit.
- Cache miss.
- Cache expiration.

**Interview questions:**

1. Why do we need caching?
2. What is cache-aside?
3. What is cache invalidation?
4. What happens when cached data becomes stale?
5. What is Redis?

## **Module 06 – Distributed Systems**

[System Design Series Part 5: Microservices Architecture - Wasil Zafar](https://images.openai.com/static-rsc-4/1GqbJ6oxfuJ8TOlmTeY3h3xiZlqgdc5tDzZ3ILq1V1POV-Tsgt8atc8pRe9w2Lniglf5k01a5IV8D8QQ2fu3Ygkfx7P0tWm430d2i1syttx_P9WFR8MoUhL1goKIWHnntzXfpginSg18aumVJD1c5YMfJD56l__BYpG65MdV0L0?purpose=inline)

[wasilzafar.com](https://www.wasilzafar.com/pages/series/system-design/system-design-microservices-architecture.html?utm_source=chatgpt.com)

**Objective:** Understand how multiple independent services work together.

| Concepts                 | Practical learning                 |
| ------------------------ | ---------------------------------- |
| Consistency Models       | Strong and eventual consistency    |
| Quorum                   | Distributed read/write decisions   |
| Leader Election          | Selecting a coordinating node      |
| Consensus                | Raft and Paxos intuition           |
| Distributed Transactions | Two-phase commit                   |
| Sagas                    | Coordinating business transactions |
| Idempotency              | Safe repeated operations           |
| Retries                  | Handling temporary failures        |
| Deduplication            | Prevent duplicate processing       |

**Practical lab:**

Design an e-commerce checkout workflow.

```
Customer
   |
   v
Order Service
   |
   v
Inventory Service
   |
   v
Payment Service
   |
   v
Shipment Service
```

What happens if payment succeeds but shipment creation fails?

Discuss compensation, retries and idempotency.

**Interview questions:**

1. What is a distributed system?
2. What is eventual consistency?
3. What is a distributed transaction?
4. What is the Saga pattern?
5. Why is idempotency important?

## **Module 07 – Messaging and Asynchronous Processing**

[Kafka vs RabbitMQ — What’s the real difference? | Dmitriy Shkarpetin](https://images.openai.com/static-rsc-4/SYfharg3q6FLOL2-H55m6dZzw3K77InbWdmkgfWL025yj0GJk_cFkoA0GYn7ySeEY9ANwiQno6a_KfZZhal4S2Kn3BtEHTFL5Ge7nQFRVajteQur1PxQBJOhM7ymPbIS-PKcqTqCkYYzPLlRqcD7WiY7iq9YjGItXtrCfVU9PHk?purpose=inline)

[linkedin.com](https://www.linkedin.com/posts/dmitriy-shkarpetin_kafka-vs-rabbitmq-whats-the-real-difference-activity-7404368059505029121-7X1R?utm_source=chatgpt.com)

**Objective:** Understand asynchronous communication between software components.

| Concepts                  | Practical learning                        |
| ------------------------- | ----------------------------------------- |
| Queue vs Pub/Sub          | Point-to-point vs event distribution      |
| Delivery Semantics        | At-most-once, at-least-once, exactly-once |
| Kafka                     | Event streaming                           |
| RabbitMQ                  | Message broker                            |
| Backpressure              | Controlling incoming workload             |
| Dead Letter Queue         | Handling failed messages                  |
| Event-Driven Architecture | Communication through events              |

**Practical lab:**

Build an order-processing system.

```
       Customer
          |
          v
     Order Service
          |
          v
      Message Queue
          |
     +----+-----+
     |          |
     v          v
Inventory    Notification
Service       Service
     |
     v
 Database
```

Implement order-created events and background consumers using RabbitMQ or Kafka.

**Interview questions:**

1. What is asynchronous programming?
2. What is a message queue?
3. What is the difference between RabbitMQ and Kafka?
4. What is a dead-letter queue?
5. What is event-driven architecture?

## **Module 08 – Architecture Patterns**

[Understanding Key Software Architecture Patterns: Monolith, Microservices, Monorepo, and More - DEV Community](https://images.openai.com/static-rsc-4/VQBWKf8ClXJPvEodjKhtJ44pOEcMt1WrH4-CEcbmUadgytWHIQ7QStrl5YPzruazGBtXTCyOmMUPqqp9vimwgIgegFVVL8nfVEA5aTFzXEfzRJtgHJfWUJipjsDGobQxtEM_z7s7A3bPSsKKgbeahtS8JPssYcPfsHAmPOT8b0M?purpose=inline)

[dev.to](https://dev.to/sahilkalra/understanding-key-software-architecture-patterns-monolith-microservices-monorepo-and-more-3m91?utm_source=chatgpt.com)

**Objective:** Understand how to organize application components and services.

| Concepts          | What students should understand         |
| ----------------- | --------------------------------------- |
| Monolith          | Single deployable application           |
| Microservices     | Independently deployable services       |
| Service Discovery | Finding service instances               |
| Circuit Breaker   | Stop repeated calls to failing services |
| Timeout           | Limit waiting time                      |
| Bulkhead          | Isolate failures                        |
| CQRS              | Separate reads and writes               |
| Event Sourcing    | Store state-changing events             |
| Multi-region      | Deploy across geographical regions      |
| Active-Active     | Multiple active deployments             |

**Practical lab:**

Take an existing monolithic e-commerce application and discuss how to evolve it into independently deployable services.

Do not split everything into microservices just because the technology allows it.

Understand the business boundaries first.

**Interview questions:**

1. Monolith vs Microservices?
2. What is dependency inversion?
3. What is a circuit breaker?
4. Explain CQRS.
5. What is event sourcing?

## **Module 09 – Reliability and Production Engineering**

[You Build It, You Run It: Engineering Excellence Through End-to-End Ownership | by Moses Mansaray | Medium](https://images.openai.com/static-rsc-4/14_IYQ0idPlraBUVEqnqW3Ln_jHdUbqujlR9-ge57skM-SRI4FqS_nQ1bWsKX77Su35cL6lpiPtWuGNpiJYL11lhwAZj6b7zJnHtaZen7N0tqYNoI7XCFuZ9dnoppj7j0BJO_rO281PNxKNGSetvuCSDu5MuS2AYXMA73ZlUoTc?purpose=inline)

[medium.com](https://medium.com/%40MansarayM/you-build-it-you-run-it-engineering-excellence-through-end-to-end-ownership-with-pride-22d9c0b47d3e?utm_source=chatgpt.com)

**Objective:** Understand what happens after software is developed and deployed.

| Concepts             | Practical learning                  |
| -------------------- | ----------------------------------- |
| Logs                 | Application events                  |
| Metrics              | Numerical measurements              |
| Traces               | Request journey across services     |
| Observability        | Understanding system behaviour      |
| SLI                  | Service Level Indicator             |
| SLO                  | Service Level Objective             |
| SLA                  | Service Level Agreement             |
| Error Budgets        | Acceptable unreliability            |
| Failure Modes        | Understanding failures              |
| Graceful Degradation | Maintaining essential functionality |
| CI/CD                | Automated build and deployment      |
| Rollbacks            | Reverting releases                  |
| Security             | Secrets and least privilege         |

**Practical lab:**

Deploy an ASP.NET Core application with:

- Docker
- CI/CD pipeline
- Centralized logging
- Health checks
- Monitoring
- Environment-based configuration
- Secure secret management

Simulate application failure and investigate using logs and metrics.

**Interview questions:**

1. What is observability?
2. What is the difference between logs, metrics and traces?
3. What is CI/CD?
4. What is graceful degradation?
5. What is the difference between SLI, SLO and SLA?

## **Module 10 – Classic System Design Problems**

[12 Qualities That Take a Software Engineer to Staff Engineer](https://images.openai.com/static-rsc-4/LRPL_bGDE0hqZkNi1VUEhQfkihLvvWBRjEUILZbibEc-gIwWOom0EPfEQad5wwTi6JqqPtJeW12nb83mfpL9P2D2oaQ-AbLt6uFUj6jWYfYY3z6cIWFiTD6hiQwgP_h2xxc9nQXSagqICOCV4mPUyy54rUwFHphaCSWYbsXJSQc?purpose=inline)

[linkedin.com](https://www.linkedin.com/pulse/12-qualities-highly-effective-softwareengineer-pratiyush-prakash-87wuc?utm_source=chatgpt.com)

**Objective:** Apply the concepts from all previous modules to realistic engineering problems.

| Design problem         | Concepts involved                        |
| ---------------------- | ---------------------------------------- |
| URL Shortener          | APIs, database, hashing, caching         |
| Rate Limiter           | Algorithms, Redis, distributed state     |
| Chat Application       | WebSockets, messaging, persistence       |
| Messaging Platform     | Queues, delivery guarantees              |
| News Feed              | Ranking, caching, fan-out                |
| Notification System    | Events, queues, retries                  |
| File Storage (Dropbox) | Object storage, synchronization          |
| Video Streaming        | CDN, storage, adaptive delivery          |
| Search Engine          | Indexing, crawling, distributed storage  |
| Ride-Hailing           | Geolocation, real-time updates, matching |
| Payment System         | Transactions, idempotency, security      |

**Practical lab requirement:**

For every system design problem, students must produce:

1. Problem statement.
2. Functional requirements.
3. Non-functional requirements.
4. High-level architecture.
5. Component diagram.
6. Database design.
7. API specifications.
8. Data flow.
9. Scaling strategy.
10. Failure-handling strategy.
11. Security considerations.
12. Trade-off analysis.

## **3. Suggested 12-week TAP implementation plan**

System design should not be taught as a collection of theoretical topics. Students should progressively implement and evolve one application.

The suggested project is **Transflower Retail Store**.

| Week | Learning focus             | Student deliverable                     |
| ---- | -------------------------- | --------------------------------------- |
| 1    | Foundations + Requirements | Requirement document and HLD            |
| 2    | Networking + REST APIs     | Customer and Product APIs               |
| 3    | Traffic Management         | Reverse proxy and load balancing        |
| 4    | Database Design            | E-commerce database                     |
| 5    | Caching                    | Redis integration                       |
| 6    | Distributed Systems        | Order and payment workflow              |
| 7    | Messaging                  | RabbitMQ / Kafka integration            |
| 8    | Architecture Patterns      | Monolith vs Microservices design        |
| 9    | Reliability                | Circuit breaker, retries, health checks |
| 10   | Observability + DevOps     | Docker, CI/CD, logging                  |
| 11   | Classic Design Problems    | URL Shortener, Chat, Notification       |
| 12   | Final Assessment           | Complete system design presentation     |

## **4. Technology stack for practical learning**

The roadmap is technology-independent, but students need hands-on implementation experience.

**Recommended TAP technology ecosystem**

[AP Quantum - Software Development](https://images.openai.com/static-rsc-4/oClSi9jYTdbXbjfovj63L2HKDjYfY1A6c0r6i6UfJGBxOaPMqHuOaTi-Xen0c3bVelZ7mH4ty-v4Y24fwQ_8IxQPqMVf3fy2CZyFOIS63GSbdRHlRs-FHZbEGT3-ddGhNMmsOSGT54E89vHC2KWx_s8Mipo3tr-HHB6A8PNxjv4?purpose=inline)

**Backend**

C#, ASP.NET Core

[William Candillon Mix!](https://images.openai.com/static-rsc-4/kUj1mkS2kKlGILz4FtFZ1CXa8HvG_AjDkz82ShbPmdIx5N5o4ld6PymXtfnhthmX-mVLeRdKWnhCzWRPhpkK-lwV7vk9cV-g__dFDQN6EmKOG6M1FE9rcXH2ibNZ0koXBAQ5BQunt5PbRh5Ul8hSX4_tbmtojX4_iFL7oQ5I0DU?purpose=inline)

**Frontend**

React, TypeScript

[MySQL là gì? Hướng dẫn Cài đặt và Sử dụng MySQL · 200Lab](https://images.openai.com/static-rsc-4/Lu_LTTKfdScx2HcnF5idtv9GgBzNQPO9Zgb-7JrTFxbimhdmSKj0wbVzYK-Q5e5OCHboG8cbRb5IrBPpymo5zv08BmS6oQfShbd3cqRbHzBFXvrQb66vQkHdC60B2BwHt-DoW4Y5QRerzls0WiH5kxar0oARp_gZKi3NFFRBrHg?purpose=inline)

**Database**

MySQL, SQL Server

[Violet 6.0 Loyalty CRM | Boost Customer Loyalty Today — SimplifiJohan](https://images.openai.com/static-rsc-4/33HWh_mE5Go7fouA-6TATelIAXMWGiNLv028-pndevo_dcpDFrW8ini6l0EFToTjX-alrysdskohgoZjXxMZYfOsoua4oH3g8D42AR3NjvlSFv0quckfIjuQvIBpqMSWWun6WY6oABn-tWWHhyxrNO6BlUkOexX-S0kzNs5-4ZQ?purpose=inline)

**Caching**

Redis

[RabbitMQ: A Powerful Message Broker for Scalable Applications](https://images.openai.com/static-rsc-4/Tw-RC9j1cPRUkiiNYNdrZD0evCh5YvnMd8llFrtHCsJ6iu3LIpjdaO3fyenX2hso0UhD3aHmZ8BLMXrwn4TC2xzBrvbaxC_uptCHK3p-xf7s2mOQTMx7hbJHqNIW0q9WjAPvpjg_4VIfvII2B8V4YsPphWNuD6QGjDkpp-irt9g?purpose=inline)

**Messaging**

RabbitMQ, Kafka

[Фриланс официальный сайт фрилансеров и самозанятых. Удаленная работа. Фриланс работа и вакансии, фрилансер, работа на дому. Freelance.ru freelancer site.](https://images.openai.com/static-rsc-4/95eGOspfxo82ymogREh3Sev1Rq7CHifAuOXanu7cHorFi62qtOheZ58a0J97pC6gyaXlp94ang8Afp4wAKPIRzyLhAuCrg-jl9v_wPkuKdTkEJ9UPNyflwVQiqZyE_3lXCZkpEYNDmnOjz6B3xEF894nke4J3BQtgXGH-Rw_hus?purpose=inline)

**Containers**

Docker

[GitHub Actions: Automatizando seus Fluxos de Trabalho - DEV Community](https://images.openai.com/static-rsc-4/kILrqPW661DNByTXwULgvXkt6Sg1lIAzq2XQsFL4pSCLFvbpJMji72c-ibFYiP1WhP32_TO3UJEeNj5LwZPGMAHg-v1c6KyQMhjkDPl1ht5DIxZbTxFb-2cpDuqkMrE3fmH5kAY5q9_qMK-wSh4n7wesqFF-Iwziyx_22Nxp46E?purpose=inline)

**CI/CD**

GitHub Actions

[«База» по метрикам в Prometheus / Хабр](https://images.openai.com/static-rsc-4/XmP7MUkeERTqQeD6lzqglEXbNUhlzxZmRlgoy88eIK8NJlnfZfQ4INKyqgR_ZXlKpEA19zUfvNi1HIjR1ObYGS-0wP92tcYdx4rFLWacQLCOvaaLrKXjhNFauAu0lZFp9PD2odqxKxBPOFr3dMk2yLBciXTNuodDCjPtKVGijoE?purpose=inline)

**Monitoring**

Prometheus, Grafana

Students following Java or Python tracks can implement the same architectural exercises using their respective backend technologies.

## **5. The Transflower system design learning methodology**

I recommend following this learning cycle for every topic.

## **The engineering learning cycle**

**1. Understand**

Study the concept and business problem.

**2. Visualize**

Draw architecture and data flow diagrams.

**3. Implement**

Write code and integrate components.

**4. Experiment**

Test performance, load and failures.

**5. Explain**

Present design decisions and trade-offs.

**6. Improve**

Refactor and evolve the architecture.

## **6. System Design Interview Assessment**

Every student should be evaluated on more than their ability to draw architecture diagrams.

| Assessment dimension             | Weight   |
| -------------------------------- | -------- |
| Requirement understanding        | 10%      |
| Component identification         | 15%      |
| Architecture design              | 15%      |
| Database design                  | 15%      |
| API and communication design     | 10%      |
| Scalability and performance      | 10%      |
| Reliability and failure handling | 10%      |
| Security                         | 5%       |
| Trade-off explanation            | 10%      |
| **Total**                        | **100%** |

### **Final student challenge**

**Problem statement: Design an online retail application capable of serving one million customers.**

Students must explain:

- How customers browse products.
- How products are searched.
- How shopping carts work.
- How inventory is reserved.
- How orders are created.
- How payments are processed.
- How notifications are delivered.
- How the system handles failures.
- How the application scales.
- How the team monitors production.

Each student must independently present the architecture, justify decisions and demonstrate a working implementation.

## **7. What should a TAP student achieve?**

Expected learning outcomes

By completing this roadmap, students should be able to:

1. Understand business requirements and convert them into technical designs.
2. Design REST APIs and backend components.
3. Model relational databases.
4. Understand caching and performance optimization.
5. Understand monolithic and microservices architectures.
6. Work with message brokers and asynchronous processing.
7. Understand distributed transactions and eventual consistency.
8. Deploy applications using Docker and CI/CD.
9. Identify and troubleshoot production failures.
10. Participate confidently in junior software engineer system design discussions.

**An important distinction:** Students should demonstrate foundational and practical understanding, not claim expertise in advanced distributed systems topics such as consensus protocols or multi-region active-active infrastructure after a 12-week introduction.

## **8. Mentor's concluding message**

Dear TAP Students,

When you learn programming, you learn how to instruct a computer.

When you learn object-oriented programming, you learn how to organize responsibilities.

When you learn database design, you learn how to organize information.

When you learn API development, you learn how components communicate.

When you learn system design, you learn how everything works together.

A good software engineer does not start by asking:

*"Which framework should I use?"*

A good software engineer starts by asking:

*"What problem are we trying to solve, who are we solving it for, and what is the simplest reliable solution?"*

Remember our Transflower learning philosophy:

# **Think beyond code.**

# **Design before implementation.**

## **Understand before choosing technology.**

**Learn → Apply → Build → Deploy → Observe → Improve**

Transflower Acceleration Program | System Design Journey

My recommendation is to make this a parallel learning track in TAP, alongside DSA, programming and project engineering. System design should grow naturally from the applications students are already building.

**The ultimate goal is not to produce students who can draw beautiful architecture diagrams. It is to develop engineers who can make sound engineering decisions.**