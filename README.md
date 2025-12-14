# Service Dashboard 

## Description
This project is a web-based dashboard that provides real-time monitoring and management of various services. It allows users to view the status, performance metrics, and logs of their services in an intuitive interface.

The motivation behind this project is learning purposes which include using latest web technologies and frameworks to build a functional and user-friendly application.

## Service Level Architecture Diagram
![Service Level Architecture Diagram](./Shared/assets/images/service-diagram.png)

## Entity Relationship Diagram 
![ERD Diagram](./Shared/assets/images/README-ServiceDashboard___ERD_Diagram.png)

### PlantUML Code

```plantuml
@startuml
hide circle
skinparam linetype ortho

title ServiceDashboard - ERD Diagram

entity "CONTACTS" as Contacts {
  * ContactId : GUID <<PK>>
  --
  FirstName : string
  LastName : string
  Email : string
  PhoneNumber : string
  CompanyName : string?
  --
  createdAt : datetime
  createdBy : string
  updatedAt : datetime
  updatedBy : string
}

entity "CONTACT_ADDRESSES" as ContactAddresses {
  * AddressId : GUID <<PK>>
  --
  ContactId : GUID <<FK>>
  AddressType : string
  Line1 : string
  Line2 : string?
  City : string
  State : string
  PostalCode : string
  Country : string
  --
  createdAt : datetime
  createdBy : string
  updatedAt : datetime
  updatedBy : string
}

entity "SERVICES" as Services {
  * ServiceId : GUID <<PK>>
  --
  Name : string
  Description : string?
  IsActive : bool
  --
  createdAt : datetime
  createdBy : string
  updatedAt : datetime
  updatedBy : string
}

entity "CONTACT_SERVICE_SUBSCRIPTIONS" as Subscriptions {
  * SubscriptionId : GUID <<PK>>
  --
  ContactId : GUID <<FK>>
  ServiceId : GUID <<FK>>
  StartDate : datetime
  EndDate : datetime?
  Notes : string?
  --
  createdAt : datetime
  createdBy : string
  updatedAt : datetime
  updatedBy : string
}

entity "PRICE_LISTS" as PriceLists {
  * PriceListId : GUID <<PK>>
  --
  Name : string
  Currency : string
  EffectiveFrom : datetime
  EffectiveTo : datetime?
  --
  createdAt : datetime
  createdBy : string
  updatedAt : datetime
  updatedBy : string
}

entity "PRICE_ITEMS" as PriceItems {
  * PriceItemId : GUID <<PK>>
  --
  PriceListId : GUID <<FK>>
  ServiceId : GUID? <<FK>>
  Description : string
  Amount : decimal
  --
  createdAt : datetime
  createdBy : string
  updatedAt : datetime
  updatedBy : string
}

entity "INVOICES" as Invoices {
  * InvoiceId : GUID <<PK>>
  --
  ContactId : GUID <<FK>>
  InvoiceNumber : string
  InvoiceDate : datetime
  DueDate : datetime
  Notes : string?
  TotalAmount : decimal
  --
  createdAt : datetime
  createdBy : string
  updatedAt : datetime
  updatedBy : string
}

entity "INVOICE_ITEMS" as InvoiceItems {
  * InvoiceItemId : GUID <<PK>>
  --
  InvoiceId : GUID <<FK>>
  ServiceId : GUID <<FK>>
  Quantity : int
  UnitPriceSnapshot : decimal
  LineTotal : decimal
  Description : string?
  --
  createdAt : datetime
  createdBy : string
  updatedAt : datetime
  updatedBy : string
}

entity "USERS" as Users {
  * UserId : GUID <<PK>>
  --
  Email : string
  DisplayName : string
  ExternalObjectId : string
  --
  createdAt : datetime
  createdBy : string
  updatedAt : datetime
  updatedBy : string
}

entity "USER_ROLES" as UserRoles {
  * UserRoleId : GUID <<PK>>
  --
  UserId : GUID <<FK>>
  RoleName : string
}

Contacts ||--o{ ContactAddresses
Contacts ||--o{ Subscriptions
Services ||--o{ Subscriptions

PriceLists ||--o{ PriceItems

Contacts ||--o{ Invoices
Invoices ||--o{ InvoiceItems
Services ||--o{ InvoiceItems

Users ||--o{ UserRoles

@enduml
