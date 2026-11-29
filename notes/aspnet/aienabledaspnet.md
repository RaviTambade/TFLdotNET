
## **AI-Enabled E-Commerce Application, Networking, TCP Socket Programming & gRPC**

**Theme:** From traditional microservices to AI-enabled, distributed, intelligent applications

## **1. Learning Context – Why Are We Building This?**

Imagine we already have an e-commerce application built using ASP.NET Core microservices.

Our application supports:

- Product catalog
- Inventory management
- Shopping cart
- Order management
- Shipment tracking

The application is functional. Customers can browse products, place orders, and track shipments. But a modern customer does not always want to navigate menus, filter products, and click through multiple pages.

A customer may simply ask:

> "I want a laptop under ₹70,000 for programming. Which one should I buy?"

Or:

> "Where is my order?"

Or:
git 
> "Can I return my product?"

This creates a new opportunity. Instead of replacing the existing e-commerce platform, we extend it with an **AI-powered conversational interface**. The AI becomes a new consumer of existing business capabilities.

## **2. The Architectural Evolution**

### **Traditional E-Commerce Architecture**

```
              Customer
                 |
                 v
           React Frontend
                 |
                 v
          ASP.NET Core APIs
                 |
       +---------+---------+
       |         |         |
       v         v         v
   Products   Orders   Inventory
       |
       v
     Database
```

Customers interact with the application through traditional screens.

### **AI-Enabled E-Commerce Architecture**

```
                  Customer
                     |
                     v
             React Chat Interface
                     |
                     v
          AI E-Commerce Assistant
              ASP.NET Core API
                     |
        +------------+-------------+
        |                          |
        v                          v
     LLM Engine                  RAG Pipeline
        |                          |
        v                          v
    Tool Calling              Vector Database
        |
        v
      MCP Client
        |
        v
      MCP Server
        |
        +----------------------------+
        |              |             |
        v              v             v
   Product APIs    Order APIs   Inventory APIs
        |              |             |
        v              v             v
     Product DB     Order DB    Inventory DB
```

### **Mentor's explanation**

The existing business application remains responsible for business rules and data. The AI assistant becomes an intelligent interaction layer. The AI does not directly manipulate the database. It understands customer intent, selects appropriate tools, and requests information or operations from existing APIs. This is an important architectural principle:

> **AI should enhance existing business capabilities, not replace business logic.**

# **3. Understanding the AI Commerce Assistant**

Our objective is to build a conversational commerce assistant using:

- ASP.NET Core 10
- C#
- React
- LLM
- Microsoft.Extensions.AI
- MCP
- Semantic Kernel (exploration/integration)
- REST APIs
- gRPC
- Local LLM using Ollama
- RAG
- Vector database

The assistant should be capable of understanding customer requirements, retrieving relevant information, and executing business operations.

### **Example conversation**

**Customer:**

> I need a laptop for software development under ₹70,000.

**AI Assistant:**

> I can help you select one. Do you prefer more RAM, a powerful processor, or longer battery life?

**Customer:**

> At least 16 GB RAM and a good processor.

The assistant now needs to perform actual product search. It does not invent product details. It invokes the product search capability through a tool.

```
Customer Question
      |
      v
LLM Understands Intent
      |
      v
SearchProducts Tool
      |
      v
Product API
      |
      v
Database
      |
      v
Product Results
      |
      v
LLM Creates Conversational Response
```

The AI model generates a response using actual data returned from the business system.

# **4. What Is MCP?**

## **Model Context Protocol**

MCP provides a standardized way for AI applications to discover and invoke tools and access contextual resources. Think of MCP as an **adapter/interface layer between AI applications and existing software capabilities**. Our e-commerce microservices already expose REST APIs. We can build an MCP Server that exposes selected business operations as tools.

For example:

| Existing Business API          | MCP Tool            |
| ------------------------------ | ------------------- |
| GET `/api/products`            | `SearchProducts`    |
| GET `/api/products/{id}`       | `GetProductDetails` |
| GET `/api/inventory/{id}`      | `CheckInventory`    |
| GET `/api/orders/{id}`         | `GetOrderStatus`    |
| POST `/api/orders`             | `CreateOrder`       |
| POST `/api/orders/{id}/cancel` | `CancelOrder`       |

### **MCP Architecture**

```
AI Application
      |
      v
   MCP Client
      |
      | MCP Protocol
      v
   MCP Server
      |
      | HTTP
      v
Existing REST APIs
      |
      v
Business Services
      |
      v
Database
```

### **Why MCP?**

Without MCP, every AI application might implement its own custom integration logic. With MCP, we can expose capabilities in a standardized way. For example, another AI application can potentially consume the same MCP server:

- E-commerce assistant
- Customer support assistant
- Internal employee assistant
- Product recommendation agent

The business APIs remain reusable.

# **5. MCP Server as an Adapter**

Consider our existing Products API.

```
GET http://localhost:5001/api/products
```

Our MCP Server can expose this API as a tool:

```
SearchProducts
```

The MCP server receives a tool invocation from the AI application. It then calls the existing REST API.

```
LLM
 |
 | Tool Call
 v
MCP Server
 |
 | HttpClient
 v
Products API
 |
 v
Product Repository
 |
 v
Database
```

The MCP server does not need to reimplement product business logic. It acts as an adapter.

### **C# project initialization**

```
dotnet new web -n EcommerceMcpServer
cd EcommerceMcpServer
```

The project will host MCP tools. We will install the appropriate MCP C# SDK packages, register HTTP clients, expose tools, and connect to existing microservices.

# **6. Understanding Tool Calling**

An LLM does not automatically have access to our database or APIs. It must be given a description of the available tools.

For example:

```
{
  "name": "SearchProducts",
  "description": "Search products using name, category or price criteria",
  "parameters": {
    "query": "string",
    "maxPrice": "number"
  }
}
```

The model understands the tool's purpose and input schema. If the customer asks:

> Find laptops under ₹70,000.

The model may determine that it should call:

```
SearchProducts(
    query = "laptop",
    maxPrice = 70000
)
```

The assistant API orchestrates the invocation. The tool executes against the actual business system.

### **Tool Calling Workflow**

```
1. Customer asks a question
2. Assistant API sends prompt + available tools to LLM
3. LLM selects a tool
4. Assistant API invokes the tool
5. MCP Server executes the tool
6. MCP Server calls REST API
7. REST API returns business data
8. Tool result is sent back to LLM
9. LLM generates a natural-language response
10. Response reaches the customer
```

Important:

**The LLM selects the tool. The application controls and executes the tool.**

This separation is essential for security, authorization, observability, and business control.

# **7. MCP Inspector – Testing Tools Independently**

Before integrating the MCP Server with the LLM, we should verify whether the server and its tools work correctly. We use **MCP Inspector** to inspect and test MCP tools.

```
npx @modelcontextprotocol/inspector
```

The inspector provides a browser-based interface to:

- Connect to MCP Server
- Discover available tools
- Inspect tool schemas
- Provide tool input
- Execute tools
- Observe tool responses
- Debug MCP communication

### **Development workflow**

```
Develop MCP Tool
       |
       v
Run MCP Server
       |
       v
MCP Inspector
       |
       v
Test Tool Independently
       |
       v
Verify API Response
       |
       v
Integrate with LLM
```

**Mentor's advice:** Never assume an AI integration works simply because the LLM produces a response. Test the underlying tool independently.

# **8. Local LLM – Running AI on Our Own Machine**

One of the important discussions was about cloud AI dependency. Cloud-based AI services can introduce:

- API costs
- Internet dependency
- Provider dependency
- Data privacy concerns
- Rate limits
- Service availability concerns

For learning and prototyping, we can run an LLM locally.

## **Ollama**

Ollama is a tool for downloading, managing, and running local AI models.

[Ollama vs vLLM: A Comprehensive Guide to Local LLM Serving | by Mustafa Genc | Medium](https://images.openai.com/static-rsc-4/6HPRC_dByLgFBYTFfbOYAwkZawSHec_Uy5IB2Z66JrOA2YnQdiU0JF_xCh8dfvGfT0q6D_zZXIUf5rcBazuWM_pEBbKXB82I4_9OnuJNPkvJaZwVA_VxFFWsTc1CXDUEnNkHcWHpiAS2vVG-sepHNyAuc5AvrPr89TAKTrRhQrU?purpose=inline)

[My Kind of LLMs: Local Language Models | by Tim Manik | Medium](https://images.openai.com/static-rsc-4/nmsvzOxQEOsLsBxv2VNlB_0sBab--iUjgxhBVGA8fUhAQ9XN5DVyUSsEfd_-1sdf0PiOEoBT57f4Ib-MNDTwdraLfM9pBQ3YN7cFYj-v5fonMrGRFTuhIe-VNbgDd0dra9z87ri5e8pcdx2luPq-k9Fa0AbAgT9J00YWkFpWJDw?purpose=inline)

[Ollama | Local AI | QuickLearnPro](https://images.openai.com/static-rsc-4/rCgiSak6IbY9qyDdhXxViCV_QpsIr7Xwr90tSbqLLyVaX8bi-8FoXYxyXfPeVsm6fXRY_LOtwK99tG0zMkowaXlv90_fRXzViDNuB5yx_cJKUkM04lz230kE3B8o07r3x4v0dFbkY6qq2M4ka0vHA3DYpgEV8bZf_cYjve-_BSw?purpose=inline)

6

### **Architecture**

```
ASP.NET Core Application
          |
          v
       HttpClient
          |
          v
     Ollama HTTP API
          |
          v
       LLM Model
          |
          v
    Generated Response
```

Our ASP.NET Core application communicates with Ollama through its HTTP API.

The AI model executes locally, depending on hardware and the model selected.

### **Example development flow**

```
1. Install Ollama
2. Download a model
3. Run the model locally
4. Verify the local API
5. Create ASP.NET Core Web API
6. Connect ASP.NET Core to Ollama
7. Send prompt
8. Receive model response
```

Example command:

```
ollama pull llama3.2
```

Run the model:

```
ollama run llama3.2
```

The application can then communicate with the locally running model.

# **9. AI Abstraction Layer – Avoid Vendor Lock-In**

Suppose we initially use Ollama. Later, the project requires a cloud-based model. Should we rewrite the entire application?

**No.**

We should design an abstraction layer between the application and the model provider.

```
                 ASP.NET Core
                      |
                      v
               AI Abstraction
                      |
             +--------+--------+
             |                 |
             v                 v
         Ollama           Cloud LLM
         Provider          Provider
```

The application should depend on abstractions instead of directly depending on one provider's implementation. This allows us to switch models according to:

- Cost
- Performance
- Hardware
- Privacy
- Availability
- Quality of response
- Customer requirements

### **Design principle**

> Depend on abstractions, not concrete implementations.

This is one of the practical applications of Dependency Inversion Principle (DIP).

# **10. RAG – Retrieval-Augmented Generation**

An LLM has general knowledge. However, our e-commerce application has company-specific information.

Examples:

- Return policy
- Warranty policy
- Shipping policy
- Product manuals
- FAQs
- Product buying guidelines
- Internal documentation

We cannot expect the LLM to know our latest policies. We need to supply relevant information at query time. This is where RAG comes into the picture.

## **RAG Pipeline**

```
             Documents
                 |
                 v
          PDF/Text Extraction
                 |
                 v
              Chunking
                 |
                 v
             Embedding
                 |
                 v
         Numerical Vectors
                 |
                 v
          Vector Database
```

When a customer asks a question:

```
Customer Question
       |
       v
   Embedding
       |
       v
Semantic Search
       |
       v
Retrieve Relevant Chunks
       |
       v
Add Context to Prompt
       |
       v
       LLM
       |
       v
Grounded Answer
```

### **Example**

Customer asks:

> Can I return my laptop after 10 days?

The system searches return-policy documents. Retrieved information:

```
Return Policy:
Products can be returned within 7 days
if they satisfy the return conditions.
```

The assistant uses the retrieved policy as context. The answer should be based on company policy rather than the model's general assumptions.

# **11. PDF Extraction – Converting Documents into Knowledge**

RAG starts with documents. We need to extract text from documents such as:

```
return-policy.pdf
shipping-policy.pdf
warranty-policy.pdf
product-manual.pdf
faq.pdf
```

### **Document processing pipeline**

```
PDF File
   |
   v
Text Extraction
   |
   v
Clean Text
   |
   v
Chunking
   |
   v
Embedding Model
   |
   v
Vector Representation
   |
   v
Vector Database
```

## **Why chunking?**

Imagine a 200-page product manual. Sending the entire document to an LLM for every customer question is inefficient. Instead, divide the document into smaller meaningful pieces.

```
Document
   |
   +---- Chunk 1: Introduction
   |
   +---- Chunk 2: Installation
   |
   +---- Chunk 3: Warranty
   |
   +---- Chunk 4: Troubleshooting
   |
   +---- Chunk 5: Maintenance
```

Each chunk is converted into a numerical vector using an embedding model. A vector represents the semantic characteristics of text.
The vector database helps retrieve relevant chunks based on similarity.

### **Example**

Question:

> How long is the warranty?

The system may retrieve:

```
Chunk 27:
This product includes a two-year manufacturer warranty.
```

The assistant receives this chunk as context.

# **12. Embeddings – Converting Meaning into Numbers**

Computers work with numerical representations. An embedding model converts text into a vector.

For example:

```
"Laptop warranty"
          |
          v
    Embedding Model
          |
          v
[0.12, 0.82, -0.31, 0.44, ...]
```

Another sentence:

```
"Product guarantee period"
          |
          v
    Embedding Model
          |
          v
[0.11, 0.79, -0.29, 0.46, ...]
```

Although the wording is different, the semantic meanings are similar. The vectors may be close in vector space. This allows semantic search rather than only keyword search.

### **Traditional Search**

```
Keyword: warranty
```

Search finds documents containing the word `warranty`.

### **Semantic Search**

```
Question: How long will the manufacturer repair
          my product if something goes wrong?
```

Semantic search can identify relevant warranty documents even if the exact word `warranty` is not present in the question.

# **13. Vector Database**

The vector database stores:

- Embeddings
- Original text chunks
- Document identifiers
- Metadata
- Source information

Conceptual representation:

| ID | Text                  | Vector        | Metadata     |
| -- | --------------------- | ------------- | ------------ |
| 1  | Return policy content | `[0.12, ...]` | Return PDF   |
| 2  | Warranty content      | `[0.32, ...]` | Warranty PDF |
| 3  | Shipping policy       | `[0.71, ...]` | Shipping PDF |

When a customer asks a question:

1. Convert the question into an embedding.
2. Search similar vectors.
3. Retrieve matching text chunks.
4. Provide them to the LLM.
5. Generate the response.

# **14. RAG and MCP – Two Different Responsibilities**

This was an important architectural discussion.

RAG and MCP are not competing technologies.

They solve different problems.

| RAG                  | MCP                         |
| -------------------- | --------------------------- |
| Retrieves knowledge  | Exposes tools/capabilities  |
| Document search      | Business operations         |
| Policies and manuals | Products, orders, inventory |
| Context generation   | Tool execution              |
| Semantic retrieval   | Structured actions and data |

## **Combined architecture**

```
                    Customer
                       |
                       v
                 AI Assistant
                       |
                       v
                      LLM
                       |
             +---------+----------+
             |                    |
             v                    v
          RAG Search          MCP Tools
             |                    |
             v                    v
      Vector Database       MCP Server
             |                    |
             v                    v
       Documents             REST APIs
                                  |
                                  v
                           Microservices
```

### **Example: Customer asks**

> What is the return policy for this laptop, and how much stock is available?

The assistant performs two types of work.

**RAG:**

Retrieve the return policy.

**MCP:**

Call the inventory API to check availability. The LLM combines both results into one conversational answer. This is a practical example of an AI application that uses both knowledge retrieval and tools.

# **15. Networking Fundamentals – Why Applications Need Communication**

During the session, we shifted from AI architecture to the fundamentals of networking. Why? Because distributed applications are made up of multiple independently running processes.

For example:

```
React Application
ASP.NET API
MCP Server
Ollama
Product Service
Order Service
Database
```

These applications may run:

- On the same computer
- On different computers
- Inside Docker containers
- On different virtual machines
- On cloud infrastructure

They must communicate.

This communication is enabled by networking.

## **16. IPC – Interprocess Communication**

IPC stands for **Interprocess Communication**. Two independent processes need a mechanism to exchange data.

Example:

```
Process A                         Process B
(Node Application)               (.NET Application)
      |                                |
      |                                |
      +---------- Communication --------+
```

Processes may communicate through:

- Pipes
- Shared memory
- Files
- Message queues
- Sockets
- HTTP
- gRPC

### **Socket Programming**

A socket is an endpoint for communication between applications. A socket-based communication system typically involves:

```
Client Application
        |
        v
      Socket
        |
        v
   TCP Network
        |
        v
      Socket
        |
        v
Server Application
```

Sockets allow applications to communicate even when they are running on separate machines.

# **17. TCP – Transmission Control Protocol**

TCP provides reliable, connection-oriented communication. Before communication begins, a connection is established between client and server.

### **TCP communication lifecycle**

```
Client                         Server
  |                               |
  |------- Connection Request ---->|
  |                               |
  |<------ Connection Accepted ---|
  |                               |
  |------- Send Data ------------>|
  |<------ Receive Response -----|
  |                               |
  |------- Send Data ------------>|
  |<------ Receive Response -----|
  |                               |
  |------- Disconnect ----------->|
```

TCP provides important characteristics:

- Connection-oriented communication
- Reliable data delivery
- Ordered delivery
- Error detection
- Stream-based communication

TCP does not understand our application messages. It only transports bytes. Our application must decide how those bytes represent messages.

# **18. Building a TCP Server in C#**

## **Step 1 – Create a project**

```
dotnet new console -n TcpServer
cd TcpServer
```

## **Step 2 – Import networking namespaces**

```
using System.Net;
using System.Net.Sockets;
using System.Text;
```

## **Step 3 – Create a TCP Listener**

```
TcpListener listener =
    new TcpListener(IPAddress.Any, 5002);
```

Here:

- `IPAddress.Any` means listen on available network interfaces.
- `5002` is the server port.

## **Step 4 – Start the server**

```
listener.Start();

Console.WriteLine("TCP Server started...");
```

The server is now listening for incoming connections.

## **Step 5 – Accept the client connection**

```
TcpClient client = await listener.AcceptTcpClientAsync();

Console.WriteLine("Client connected...");
```

`AcceptTcpClientAsync()` waits for an incoming client connection.

When the client connects, it returns a `TcpClient`.

## **19. TCP Interactive Communication**

A connected client and server can exchange messages through network streams.

```
Client
   |
   v
TcpClient
   |
   v
NetworkStream
   |
   v
Server
```

The stream contains bytes. We convert bytes into text when required.

### **Server-side conversation flow**

```
Client sends greeting
        |
        v
Server reads bytes
        |
        v
Converts bytes to string
        |
        v
Processes message
        |
        v
Creates response
        |
        v
Converts response into bytes
        |
        v
Writes bytes to stream
        |
        v
Client receives response
```

### **Conceptual code**

```
NetworkStream stream = client.GetStream();

byte[] buffer = new byte[1024];

int bytesRead = await stream.ReadAsync(buffer);

string message =
    Encoding.UTF8.GetString(buffer, 0, bytesRead);

Console.WriteLine($"Client says: {message}");
```

To respond:

```
string response = "Hello from TCP Server";

byte[] responseBytes =
    Encoding.UTF8.GetBytes(response);

await stream.WriteAsync(responseBytes);
```

This is the foundation of interactive communication.

# **20. Understanding Network Streams**

A stream represents a continuous flow of data. It does not automatically represent one complete message. For example, a client sends:

```
Hello Server
```

TCP transports bytes.

The server might read:

```
Hello
```

and then another read:

```
 Server
```

Or it might receive the complete message in one read.

Therefore:

> TCP is a byte stream, not a message protocol.

Production applications need framing mechanisms, such as:

- Length-prefixed messages
- Delimiter-based messages
- Structured serialization
- Protocol-specific framing

This is why we should not assume that one `ReadAsync()` corresponds to one complete message.

# **21. TCP Troubleshooting – Connection Refused**

During practical implementation, we encountered a common networking problem.

```
Connection refused
```

Why does this happen?

Possible reasons:

1. Server application is not running.
2. Server is not listening on the expected port.
3. Client is using the wrong IP address.
4. Client is using the wrong port.
5. Firewall is blocking communication.
6. Server is bound to a different network interface.

### **Troubleshooting checklist**

```
Client
  |
  v
Is server running?
  |
  +---- No ----> Start server
  |
  +---- Yes
          |
          v
Is correct port listening?
          |
          +---- No ----> Verify port configuration
          |
          +---- Yes
                  |
                  v
Check firewall
                  |
                  v
Check IP address
                  |
                  v
Test connection
```

During our prototype, the TCP server was configured to listen on port `5002`. The Windows Defender Firewall may need to allow the application or port, depending on the environment.

# **22. Stateful and Stateless Communication**

## **Stateful communication**

A connection is established and maintained.

```
Client
   |
   | Connection Established
   |
   +---- Message 1
   +---- Message 2
   +---- Message 3
   +---- Message 4
   |
   | Disconnect
```

The server may maintain connection-specific information during the session.

Examples:

- TCP connections
- WebSockets
- Persistent communication channels

## **Stateless communication**

Each request can be processed independently.

```
Request 1 ---> Server ---> Response 1

Request 2 ---> Server ---> Response 2

Request 3 ---> Server ---> Response 3
```

Examples:

- Typical REST API requests
- HTTP request/response interactions

A REST API does not inherently require the server to maintain conversational state between requests. The application may still maintain state separately using databases, caches, sessions, or tokens.

### **Mentor discussion**

A stateful connection does not necessarily mean that the business application must store user state. Likewise, stateless HTTP does not mean that the application has no data or session information. These are different architectural concepts.

# **23. gRPC – Remote Procedure Call**

Now imagine we have applications written using different programming languages.

```
C# Application
      |
      v
   gRPC Server
      ^
      |
Python Application
```

Can a Python application communicate with a C# application? Yes.

Can JavaScript communicate with a C# application? Yes.

Can Java communicate with a Python service? Yes.

This is the problem gRPC helps solve. gRPC is a high-performance RPC framework that enables communication between distributed applications. It uses a service contract to define the communication structure.

## **24. RPC – Remote Procedure Call**

Normally, we call a method within our application.

```
GreeterService service = new GreeterService();

string message = service.SayHello("Ravi");
```

The method executes locally.

In Remote Procedure Call, the method is exposed through a network communication mechanism.

Conceptually:

```
Client Application
       |
       v
SayHello("Ravi")
       |
       v
Network Communication
       |
       v
Remote Server
       |
       v
SayHello Implementation
       |
       v
Response
```

The developer experiences an operation similar to calling a method, but the actual execution happens on a remote server.

# **25. Protocol Buffers – Defining the Contract**

gRPC uses Protocol Buffers (Protobuf) to define service contracts and messages.

The file extension is:

```
.proto
```

Example:

```
syntax = "proto3";

option csharp_namespace = "GrpcGreeterServer";

package greet;

service Greeter {
    rpc SayHello (HelloRequest) returns (HelloReply);
}

message HelloRequest {
    string name = 1;
}

message HelloReply {
    string message = 1;
}
```

## **26. Understanding the&#x20;**`.proto`**&#x20;File**

### `syntax`

```
syntax = "proto3";
```

Defines the Protocol Buffers syntax version.

### `package`

```
package greet;
```

Defines a logical package namespace.

### `service`

```
service Greeter {
    rpc SayHello (HelloRequest) returns (HelloReply);
}
```

Defines a service and its remote procedure.

### `message`

```
message HelloRequest {
    string name = 1;
}
```

Defines a request data structure.

### **Field number**

```
string name = 1;
```

The number `1` is the field number used by the Protobuf encoding. It is not simply a property index. Field numbers are part of the wire-format contract and should be preserved when evolving the message schema.

# **27. IDL – Interface Definition Language**

The `.proto` file acts as a contract between client and server.

It describes:

- Service name
- Remote methods
- Request messages
- Response messages
- Data types
- Field identifiers

This is similar to the role of other interface description technologies.

| Technology | Contract / Interface |
| ---------- | -------------------- |
| gRPC       | `.proto`             |
| REST APIs  | OpenAPI / Swagger    |
| SOAP       | WSDL                 |
| COM        | Interfaces / IDL     |
| CORBA      | IDL                  |

### **Why is a contract important?**

Suppose the server is developed in C#. The client is developed in Python. The client does not need to understand the internal implementation of the C# server. Both applications need to understand the same contract.

```
           greet.proto
                |
         +------+------+
         |             |
         v             v
     C# Server     Python Client
     Generated     Generated
       Types         Types
         |             |
         +------ RPC --+
```

This is the foundation of cross-language interoperability.

# **28. gRPC Architecture**

```
              greet.proto
                   |
       +-----------+-----------+
       |                       |
       v                       v
  C# gRPC Server         Python gRPC Client
       |                       |
       v                       v
  Greeter Service         Stub / Client
       |                       |
       +--------- Network -----+
```

The `.proto` contract generates the code required for communication. The client uses a generated stub. The server implements the service. The gRPC infrastructure handles the remote communication.

# **29. gRPC Server – C# Implementation**

The server implements the contract. Conceptually:

```
public class GreeterService : Greeter.GreeterBase
{
    public override Task<HelloReply> SayHello(
        HelloRequest request,
        ServerCallContext context)
    {
        return Task.FromResult(
            new HelloReply
            {
                Message = $"Hello {request.Name}"
            });
    }
}
```

The service implementation receives a request and produces a response. The framework handles communication between the client and server.

# **30. gRPC Client – Python**

The Python application can consume the same gRPC server. The development process:

```
1. Install Python
2. Install grpcio
3. Install grpcio-tools
4. Generate Python code from .proto
5. Create gRPC channel
6. Create client stub
7. Invoke SayHello()
8. Receive response
```

Install packages:

```
pip install grpcio grpcio-tools
```

Generate Python code from the contract:

```
python -m grpc_tools.protoc \
    -I. \
    --python_out=. \
    --grpc_python_out=. \
    greet.proto
```

The generated files contain:

- Message classes
- Client stubs
- Service-related definitions

The Python client can then invoke the C# server.

# **31. Cross-Language Interoperability**

The key learning from this prototype:

**The language is not the communication boundary. The protocol and contract are the communication boundary.**

```
        Business Application
                |
                v
         gRPC Contract
                |
       +--------+--------+
       |                 |
       v                 v
      C#               Python
       |                 |
       v                 v
   .NET Runtime      Python Runtime
```

Different languages can work together. This is important in distributed systems because organizations may have applications developed using:

- C#
- Python
- Java
- JavaScript / TypeScript
- Go

The architecture should allow each team to select the right technology while maintaining interoperability.

# **32. gRPC vs REST**

| Feature           | REST                              | gRPC                              |
| ----------------- | --------------------------------- | --------------------------------- |
| Communication     | HTTP-based                        | HTTP/2-based                      |
| Data format       | Commonly JSON                     | Protobuf by default               |
| Contract          | OpenAPI, optional                 | `.proto`                          |
| Human readability | JSON is easy to read              | Binary serialization              |
| Code generation   | Optional                          | Commonly used                     |
| Performance       | Depends on payload/implementation | Often efficient                   |
| Communication     | Request/response                  | Unary and streaming RPC           |
| Browser support   | Native                            | Requires gRPC-Web or intermediary |
| Use case          | Public APIs, web services         | Service-to-service communication  |

### **When should we use REST?**

- Public APIs
- Web/mobile applications
- CRUD operations
- Broad ecosystem compatibility
- Simple integrations

### **When should we use gRPC?**

- Internal microservice communication
- High-performance communication
- Strongly typed contracts
- Cross-language services
- Streaming communication
- RPC-based architecture

We should not select technology based on popularity alone. We select based on communication requirements.

# **33. Microservices – Supporting Infrastructure**

A microservice architecture is not simply a collection of Web APIs. As applications become distributed, several supporting capabilities become essential.

```
                 Microservices
                      |
        +-------------+--------------+
        |             |              |
        v             v              v
 Authentication   Networking      Logging
        |             |              |
        v             v              v
 Session Mgmt    RPC / HTTP     Observability
        |             |              |
        v             v              v
 Performance    Communication    Monitoring
```

Important infrastructure concerns:

| Concern            | Purpose                                  |
| ------------------ | ---------------------------------------- |
| Authentication     | Verify identity                          |
| Authorization      | Control access                           |
| Session management | Maintain session information             |
| Logging            | Record application activities            |
| Observability      | Understand application behavior          |
| Performance        | Measure latency and throughput           |
| Networking         | Enable communication                     |
| RPC                | Remote procedure invocation              |
| Monitoring         | Detect failures and operational problems |

These are essential skills for developers moving from a simple application to distributed systems engineering.

# **34. Hardware Requirements for Local AI Development**

We discussed local AI model execution and hardware requirements. The objective is not to force every student to own a GPU. The objective is to understand the architecture and experiment with the available resources.

### **Suggested development configurations**

| Configuration              | Learning capability                                 |
| -------------------------- | --------------------------------------------------- |
| 8 GB RAM                   | Basic programming; limited model experimentation    |
| 16 GB RAM                  | Practical experimentation with smaller local models |
| 32 GB RAM                  | More comfortable local AI development               |
| NVIDIA GPU with 8 GB+ VRAM | Better performance for compatible models            |

Actual model performance depends on:

- Model size
- Quantization
- Available RAM
- GPU VRAM
- CPU
- Storage
- Context length
- Runtime configuration

### **Important learning principle**

Students can understand:

- LLM architecture
- Prompting
- AI abstractions
- Tool calling
- MCP
- RAG
- Embeddings
- Vector search

Even if their local hardware cannot execute large models. The architecture remains the same.

# **35. Docker and Deployment Exploration**

We also explored application infrastructure and local development environments. A developer should become familiar with:

- Docker Desktop
- Containers
- Web servers such as nginx
- ASP.NET Core hosting
- Local AI runtimes
- Port configuration
- Networking between services

### **Typical local development environment**

```
Developer Laptop
       |
       +---- React Application
       |
       +---- ASP.NET Core API
       |
       +---- MCP Server
       |
       +---- Ollama
       |
       +---- Vector Database
       |
       +---- Docker Containers
```

The goal is to learn how multiple components work together, not merely how to write code inside one project.

# **36. Sprint 1 – Build the Foundation**

The immediate objective is deliberately small.

> Build a runnable ASP.NET Core 10 application and establish communication with a local LLM.

Do not attempt to build the complete AI e-commerce application on day one.

## **Sprint 1 Objective**

```
ASP.NET Core 10 Web API
        |
        v
AI Abstraction / Client
        |
        v
Ollama Local API
        |
        v
Local LLM
        |
        v
Generated Response
```

### **Tasks**

- Create .NET 10 Web API
- Create solution in VS Code
- Configure application settings
- Install and run Ollama
- Download a local model
- Verify model inference from terminal
- Connect .NET application to Ollama
- Create AI service abstraction
- Create API endpoint to accept prompts
- Return model-generated response
- Test using Postman
- Document setup and execution steps

### **Sprint 1 Deliverable**

A working application:

```
POST /api/assistant/chat
```

Request:

```
{
  "message": "Explain the difference between product and inventory."
}
```

Response:

```
{
  "response": "A product represents what the business sells..."
}
```

The response should come from the local LLM. **The first milestone is connectivity and a working end-to-end path—not the full chatbot.**

# **37. Sprint 2 – Add MCP Tool Calling**

Once the ASP.NET Core application can communicate with the local LLM, we extend it.

### **Objective**

Allow the AI to interact with actual e-commerce APIs.

```
Customer
   |
   v
Assistant API
   |
   v
Local LLM
   |
   v
Tool Selection
   |
   v
MCP Client
   |
   v
MCP Server
   |
   v
Products / Inventory / Orders
```

### **Tasks**

- Create MCP Server using C#
- Configure HTTP clients
- Connect to Products API
- Connect to Inventory API
- Connect to Orders API
- Implement `SearchProducts`
- Implement `GetProductDetails`
- Implement `CheckInventory`
- Implement `GetOrderStatus`
- Test using MCP Inspector
- Integrate MCP Client with Assistant API
- Test LLM tool selection

### **Sprint 2 Deliverable**

A customer can ask:

> Find laptops below ₹70,000.

The assistant calls the actual Products API and returns the results.

# **38. Sprint 3 – Add RAG**

### **Objective**

Teach the assistant to answer questions using business documents.

```
PDF Documents
      |
      v
Text Extraction
      |
      v
Chunking
      |
      v
Embedding Generation
      |
      v
Vector Database
      |
      v
Semantic Search
      |
      v
LLM Context
      |
      v
Answer
```

### **Tasks**

- Collect product manuals
- Collect FAQs
- Collect return policies
- Collect warranty policies
- Collect shipping policies
- Extract text from PDFs
- Implement chunking
- Generate embeddings
- Configure vector database
- Implement semantic search
- Retrieve context
- Add retrieved context to prompts
- Test grounding and answer quality

### **Sprint 3 Deliverable**

The assistant can answer:

> What is your return policy?

using the actual company documents.

# **39. Sprint 4 – React Chat Interface**

### **Objective**

Create a conversational user interface.

```
                  React UI
                     |
                     v
              Chat Component
                     |
                     v
             Assistant Web API
                     |
                     v
                AI Engine
                     |
          +----------+----------+
          |                     |
          v                     v
         RAG                   MCP
          |                     |
          v                     v
      Documents            Business APIs
```

### **Features**

- Chat input
- Conversation history
- Loading indicator
- Error handling
- AI response rendering
- Product cards
- Order details
- Suggested prompts
- Session management

# **40. Sprint 5 – Complete AI E-Commerce Assistant**

The complete application combines all previous components.

```
                   Customer
                      |
                      v
                 React UI
                      |
                      v
             ASP.NET Assistant API
                      |
                      v
                AI Orchestrator
                      |
              +-------+-------+
              |               |
              v               v
             RAG             MCP
              |               |
              v               v
        Vector Database   Business Tools
                              |
                +-------------+-------------+
                |             |             |
                v             v             v
             Products      Inventory      Orders
                |             |             |
                +-------------+-------------+
                              |
                              v
                        Business Data
```

### **Example user scenarios**

**Scenario 1 – Product discovery**

> Recommend a laptop for software development under ₹70,000.

The assistant searches products, compares specifications, and provides recommendations based on actual available products.

**Scenario 2 – Inventory**

> Is this laptop available in stock?

The assistant invokes the inventory tool.

**Scenario 3 – Order tracking**

> Where is my order?

The assistant invokes the order status tool.

**Scenario 4 – Return policy**

> Can I return this laptop?

The assistant retrieves the relevant policy using RAG.

**Scenario 5 – Combined intelligence**

> Find a laptop under ₹70,000, check its availability, and tell me the warranty.

The assistant may combine:

- Product search through MCP
- Inventory through MCP
- Warranty information through RAG

# **41. Student Learning Roadmap**

This session connected several disciplines that students often learn independently.

### **From Developer to AI Application Engineer**

1. **Application Development** — ASP.NET Core Web API
2. **Networking Fundamentals** — TCP, sockets, IPC
3. **Distributed Communication** — REST, RPC, gRPC
4. **AI Fundamentals** — LLMs, prompts, local inference
5. **AI Integration** — Microsoft.Extensions.AI and abstractions
6. **Tool Integration** — MCP and tool calling
7. **Knowledge Retrieval** — RAG, chunking, embeddings
8. **Application Engineering** — React, ASP.NET, microservices
9. **Deployment** — Docker, infrastructure, configuration
10. **Production Readiness** — security, observability, evaluation

## **How these concepts are connected**

```
Programming
    |
    v
Application Development
    |
    v
Networking
    |
    v
Distributed Systems
    |
    v
Microservices
    |
    v
AI Integration
    |
    +-------> LLM
    |
    +-------> MCP
    |
    +-------> RAG
    |
    v
AI-Enabled Applications
    |
    v
Production Engineering
```

# **42. Practical Assignment for TAP Students**

## **Assignment: Build an AI-Enabled E-Commerce Assistant**

### **Problem Statement**

Build a conversational assistant for an existing e-commerce application.

The assistant should use a local LLM, existing REST APIs, MCP tools, and RAG.

### **Mandatory Components**

| Component           | Technology                            |
| ------------------- | ------------------------------------- |
| Frontend            | React                                 |
| Backend             | ASP.NET Core 10                       |
| AI                  | Local LLM                             |
| AI integration      | Microsoft.Extensions.AI / abstraction |
| Tool integration    | MCP                                   |
| Business APIs       | Existing REST microservices           |
| Knowledge retrieval | RAG                                   |
| Embeddings          | Embedding model                       |
| Vector storage      | Vector database                       |
| Testing             | Postman + MCP Inspector               |
| Deployment          | Docker (where applicable)             |

### **Functional Requirements**

- Product search
- Product comparison
- Price filtering
- Inventory checking
- Order tracking
- Return policy retrieval
- Warranty information retrieval
- Conversational interface
- AI-generated responses grounded in retrieved data
- Tool execution through MCP
- Error handling
- API logging

# **43. Assessment Rubric**

| Assessment Area                 | Weight   |
| ------------------------------- | -------- |
| Architecture understanding      | 15%      |
| ASP.NET Core implementation     | 15%      |
| Networking and communication    | 10%      |
| gRPC / interoperability         | 10%      |
| Local LLM integration           | 15%      |
| MCP tool implementation         | 15%      |
| RAG implementation              | 10%      |
| Testing and debugging           | 5%       |
| Demonstration and communication | 5%       |
| **Total**                       | **100%** |

The assessment should focus on whether the student understands the architecture and can explain the flow—not just whether AI generated the code.

# **44. Mentor's Closing Message**

Today's session was not about learning one framework or one library. We started with an existing e-commerce application and explored how it can evolve into an AI-enabled intelligent system. We moved through multiple layers of software engineering:

- Microservices
- REST APIs
- AI Assistant Architecture
- LLM Integration
- MCP
- RAG
- Local AI models
- TCP Socket Programming
- IPC
- gRPC
- Protocol Buffers
- Cross-language interoperability
- Deployment infrastructure

The important realization is that **AI application development is not only about prompting an LLM.** An AI engineer must understand the application, its business capabilities, communication mechanisms, data, architecture, security, and deployment.

> **AI can generate code. But understanding architecture helps you decide where that code belongs, how components communicate, and whether the complete system works correctly.**

For Transflower students, this is the transition from:

**Learning syntax → Building applications → Understanding systems → Engineering intelligent solutions.**

## **Today's Architecture in One Picture**
 
```
                 CUSTOMER
                    |
                    v
                REACT UI
                    |
                    v
        ASP.NET CORE AI ASSISTANT
                    |
                    v
             AI ORCHESTRATION
                    |
          +---------+---------+
          |                   |
          v                   v
         LLM                 RAG
          |                   |
          v                   v
       MCP TOOLS        VECTOR DATABASE
          |
          v
      MCP SERVER
          |
          v
     REST / gRPC
          |
    +-----+------+------+
    |            |      |
    v            v      v
 PRODUCTS      ORDERS  INVENTORY
    |            |      |
    +------------+------+
                 |
                 v
             DATABASES
```

