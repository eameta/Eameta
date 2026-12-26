# Eameta Middleware Platform

**English** | [简体中文](README.md)

Eameta Middleware Platform (hereafter "Eameta") is a self-hosted, zero-code software platform built around one design principle: **"express every requirement in the simplest way."**

> Eameta is short for Easy Meta, pronounced /iːˈmɛtə/.
>
> Easy Meta, Easy Build — simple metadata, effortless building.

<div align="center">
  <p>
    💻 <strong>Live demo:</strong> <a href="http://ea-test3.saas86.com">ea-test3.saas86.com</a> |
    ☕️ <strong>Website:</strong> <a href="https://www.eameta.com">www.eameta.com</a>
  </p>
</div>

---
## What can Eameta do?

Without writing application code, you can quickly build all kinds of database-backed B/S applications, such as Management Information Systems (MIS), Office Automation (OA), Workflow Management (WFM), Warehouse Management Systems (WMS), Purchase–Sales–Inventory (PSI), Project Management (PM), Enterprise Resource Planning (ERP), Production Management (MRP), and websites.

---
## Design philosophy

Eameta's design philosophy is **"describe every requirement in the simplest way."** This statement has several layers of meaning:

1. The way requirements are expressed must be simple, must stay grounded in real business needs, and must be easy to understand.
2. If a requirement is so complex that it cannot be described simply, it is not a good fit for Eameta.
3. After years of research and practice, we chose metadata to describe business requirements. Metadata is simple, powerful, and flexible.
4. Metadata is not the only means we use — other approaches are employed as well. The criterion is always simple and sufficient for the need.

Based on this philosophy, Eameta offers three advantages — simple, convenient, and flexible:

### Simple
1. **Simple to install and deploy:** data and design information live in the same database, so version mismatches cannot cause problems.
2. **Simple to use:** what you see is what you get; you can design and use the system at the same time (change it while using it).

### Convenient
1. **Convenient to use:** designing and using only require a browser.
2. **Convenient to maintain:** design information is packaged as application packages; the runtime and application packages can be upgraded online.

### Flexible

1. **Flexible across systems:** supports Windows and Linux, and databases such as SQL Server, PostgreSQL, and openGauss.
2. **Flexible to changing requirements:** plugins are supported, so complex needs can be met by developing new plugins.

---
## Why Eameta is efficient

In application development, many projects face a familiar reality:

The closer a project gets to launch, the more requirement changes flood in. Even seemingly small changes can trigger a chain reaction — disrupting the original rhythm and delaying the launch date. If core logic is involved, they also add a great deal of repeated development cost, affect system stability, and substantially increase testing and fixing effort. Over time this drives up the project's overall cost, traps the team in ongoing churn, and makes it hard to hit the project goals on schedule.

Eameta's efficiency runs through the **entire application development lifecycle**. It focuses on these common industry pain points, with advantages in four stages:

- **Design and debug in parallel — avoid late change risk early**

  The platform supports designing and using at the same time. While a project is being developed, users can already test every finished feature and give adjustment feedback immediately. The development team can confirm delivered features with users in real time, which in turn validates the earlier requirements research and architecture design, exposes gaps early, and corrects deviations before they compound — laying a solid foundation for later work and reducing the likelihood of large-scale late adjustments.

- **Control the scope precisely in trial operation — reduce system-wide impact**

  During trial operation, even when users request a wide-reaching adjustment, the platform's meta-model architecture lets you quickly analyze the affected scope and related modules, so impacts stay under control and every change is traceable. Because the platform is built on meta-models, business-level changes mainly touch the corresponding business meta-models, minimizing impact on the underlying core code and overall architecture — greatly reducing the traditional risk of "a small change causing a system-wide breakdown."

- **Run two systems in parallel during the warranty period — stability and responsiveness together**

  After go-live, during the warranty period, a production system and a development system run in parallel. Requested adjustments are implemented and fully tested on the separate development system first; once confirmed, the application package is exported and imported into production for a seamless update. This keeps production stable, minimizes disruption to normal use, and still responds quickly to users — balancing change and stability.

- **Efficient maintenance and iteration after handover — a lower bar for future development**

  After final delivery, the meta-model architecture makes bug diagnosis and fixing far easier than analyzing traditional code: you can quickly stand up a dedicated development system to reproduce and fix an issue. If the customer needs a phase-two project, developers do not have to start from scratch parsing complex code — the meta-models quickly convey the overall architecture of the phase-one application, and design ideas can be validated on the development system, shortening the ramp-up and delivery of phase two and creating an efficient hand-off across the whole lifecycle.

In short, through **synchronous collaboration across the whole process, precise meta-model control, safe parallel systems, and low-barrier rapid iteration**, Eameta addresses the traditional difficulties of late changes, high risk, and low efficiency. It keeps projects on schedule and on budget while adapting flexibly to user needs, improving efficiency from development and testing through operations and iteration, and helping enterprises meet the practical challenges of digital transformation.

---
## Open-source policy

Eameta believes in being **transparent, open, and co-built**. We open-source the core runtime code to the community, removing concerns about a "black box" system, and warmly invite developers, technology enthusiasts, and industry peers to learn, exchange, and grow with us — every suggestion and piece of feedback drives our continued improvement.

**What is open-sourced**

This release open-sources **all core runtime code** under the Mulan Permissive Software License v2 (PSL v2), permitting compliant commercial use and further development. The designer code is not open-sourced yet; that only affects the platform's visual design features and does not affect the stable operation of exported applications.

> Example: a vendor uses the Eameta platform (with the designer) to design an application and export an application package; the customer is deployed a runtime-only, open-source Eameta platform, imports the package, and the application runs normally — keeping the business stable.

**Experience, rebuilt and upgraded**

Chengdu Wenshuang Software has been deeply engaged in the zero-code field since 2003. Our previous-generation closed-source platform has powered mature products such as OA, CRM, and ERP, and has proven its stability and practicality in many generic and custom projects.

The new-generation Eameta platform inherits those core strengths and upgrades them in depth:

- Cross-platform .NET 6+ architecture, compatible with multiple domestic databases and adapted to the Xinchuang (domestic IT) ecosystem;
- Re-engineered meta-models: clearer logic and a gentler learning curve;
- Plugin-based and configuration-driven, making the platform notably more business-agnostic and adaptable to different scenarios.

**Build the future with us**

Whether you are an existing user or a new partner, we hope you find value here and contribute your wisdom — let's push zero-code development toward a more open, more capable, and more accessible future together!

<div align="center">
  <p>
    💻 <strong>Live demo:</strong> <a href="http://ea-test3.saas86.com">ea-test3.saas86.com</a> |
    ☕️ <strong>Website:</strong> <a href="https://www.eameta.com">www.eameta.com</a>
  </p>
</div>

---
## Introduction

### What is Eameta Middleware Platform?

Eameta Middleware Platform is a relational-database-backed, metadata-driven, zero-code, cross-platform business middleware software platform.

With Eameta, you can quickly build all kinds of database-backed B/S applications without writing much code, including but not limited to:

Management Information Systems (MIS), Office Automation (OA), Workflow Management (WFM), Warehouse Management Systems (WMS), Purchase–Sales–Inventory (PSI), Project Management (PM), Enterprise Resource Planning (ERP), Production Management (MRP), digital dashboards, portal websites, and more.

### What value does Eameta bring?

#### Focus on the business

It hides the details of traditional coding, letting developers focus on the business application itself and lowering development cost.

#### Simple and flexible

**Simple:** simple to install and deploy (data and design information live in the same database), simple to use (what you see is what you get; design and use at the same time).

**Convenient:** convenient to use (only a browser is needed), convenient to maintain (design information is packaged as application packages; runtime and packages can be upgraded online).

**Flexible:** adapts flexibly to changing requirements and to a wide range of hardware and software environments.

#### Xinchuang (domestic IT) ready

The platform supports the domestic ecosystem: it deploys and runs stably on multiple domestic operating systems and databases, with the relevant certifications and compatibility accreditations.

---
## Code layout

> Code is prefixed with `Ea`, not `Em`, because in Easy Meta the emphasis is on Easy. Metadata is the main way the platform implements features, but not the only way — Easy is the core of the design philosophy, hence the `Ea` prefix.

### Core libraries

``` 
base
    ├── Ea.Kernel                   // Kernel and meta-model base layer
    ├── Ea.Data                     // Database layer
    ├── Ea.Meta                     // Meta-model and "reality" layer
    ├── Ea.Web                      // Web layer
    ├── Ea.Logging.Log4Net          // Logging module
    ├── Ea.Web.Update               // Online upgrade (operations)
    └── ReverseProxy                // Reverse proxy (operations)
```

### Plugins

``` 
addins
    ├── Aliyun                      // [folder] Aliyun
    │      └── Ea.Aliyun.Oss        // Aliyun OSS plugin
    ├── Net                         // [folder] Network plugins
    │      └── Ea.Net.CzIp          // IP address to location plugin
    └── Workflowing                 // [folder] Workflow
           ├── Ea.Workflowing       // Workflow base plugin
           └── Ea.Workflowing.Web   // Workflow web plugin

```

---
## Platform architecture

### Main meta-model hierarchy

```mermaid
graph LR
Module --> Entity
Entity --> Field
Field --> Formula
Entity --> InterComputing
Entity --> Listener
Entity --> Operation
Operation --> Page
Module --> Page
Module --> PermissionPoint
Entity --> PermissionDataRange
```

### Permission relationships

```mermaid
graph LR
AuthorizationTarget --> Module
Module --> PermissionPoint
AuthorizationTarget --> PermissionPoint
PermissionPoint --> Page
PermissionPoint --> Operation
PermissionPoint --> PermissionDataRange
PermissionDataRange --> Operation
Operation --> Page
PermissionPoint --> Control
Page --> Menu
```

### Data relationships

```mermaid
graph LR
Operation --> Insert
Operation --> Update
Operation --> Delete
Insert --> DataListener
Update --> DataListener
Delete --> DataListener
Insert --> NumericShiftComputing
Update --> NumericShiftComputing
Delete --> NumericShiftComputing
Insert --> DependencyComputing
Update --> DependencyComputing
Delete --> DependencyComputing
DataListener --> ActionSet
ActionSet --> OtherAction
ActionSet --> InsertAction
ActionSet --> UpdateAction
ActionSet --> DeleteAction
NumericShiftComputing -->|Create target| InsertAction
NumericShiftComputing -->|Difference| UpdateAction
DependencyComputing -->|Sync insert| InsertAction
DependencyComputing -->|Sync update| UpdateAction
DependencyComputing -->|Sync delete| DeleteAction
```

```mermaid
graph LR
InsertAction --> Insert
UpdateAction --> Update
DeleteAction --> Delete
```

---
## Installation

1. On Windows, download and install **Eameta Application Manager**, then create an application in it. See the documentation for details.
2. On Linux, download the [http://runtime.eameta.com/v1/install.sh](http://runtime.eameta.com/v1/install.sh) script and run it to install.
3. The installation above does not include the database, so prepare the database in advance. Windows supports SQL Server 2008 R2 or later, including the Desktop/Express edition. Linux supports PostgreSQL and openGauss, with no strict version requirement.

---
## Notes

1. This project is the core code of the Eameta Middleware Platform (Software Copyright Registration No. 13962398 / 软著登字第13962398号). It runs independently and does not depend on closed-source code. Eameta is a database-backed, metadata-driven, zero-code, cross-platform business middleware software platform developed by Chengdu Wenshuang Software Co., Ltd.
2. The purpose of open-sourcing is to remove users' concerns and to learn, exchange, and grow together; your criticism and suggestions are most welcome.
3. This project is licensed under the Mulan Permissive Software License v2 (PSL v2).
4. The code not open-sourced in this release is the designer-related plugins. Without them only the design features are missing — the platform still runs. To try the design features, download and install it for free and enable the design feature, or try it online: [http://ea-test3.saas86.com](http://ea-test3.saas86.com/ "http://ea-test3.saas86.com").
5. Wenshuang's existing mature products are built on the previous-generation zero-code platform, including OA, CRM, ERP, etc. Online demo: [http://crm.guanli360.com/](http://crm.guanli360.com/).
6. The previous-generation platform dates back to 2003. After years of iteration it can solve many information-management problems with zero code, proven in both generic products and many custom projects.
7. The new platform shares much with the previous generation:
   1. Many models from the previous generation exist in the new platform with similar usage.
   2. Installation and deployment are basically the same.
8. Advantages of the new platform over the previous generation:
   1. Cross-platform: built on .NET 6+, supporting Windows and Linux, databases such as SQL Server, PostgreSQL, and openGauss, and the Xinchuang (domestic IT) ecosystem of domestic hardware and software.
   2. Meta-models were re-engineered: similar models were removed or merged, making the logic clearer and the learning curve gentler.
   3. Better business-agnosticism: embedded-level tables and the organization-structure plugin are gone; many features previously provided by plugins are now model configuration in the new platform, improving adaptability to different requirements.

---
## Certifications

<img alt="Eameta Middleware Platform software copyright registration certificate" src="./open/certificate1.jpg"/>
<img alt="openEuler technology evaluation certificate" src="./open/openEuler1.jpg"/>
<img alt="openGauss technical certification" src="./open/openGauss1.jpg"/>
<img alt="Kunpeng technical certification" src="./open/kunpeng1.jpg"/>

---
## Screenshots

### Home page
1. Login-style home page
<img alt="Login-style home page" src="./open/first1.png"/>
2. Portal-style home page (Eameta can also build dynamic portal sites)
<img alt="Portal-style home page" src="./open/first2.png"/>

### Designer overview
<img alt="Designer overview" src="./open/design-desktop.png"/>

### Form design
1. Form overview
<img alt="Form design: form overview" src="./open/bentity0.png"/>
2. Add a table
<img alt="Form design: add a table" src="./open/bentity-add.png"/>
3. Configure a table
<img alt="Form design: configure a table" src="./open/bentity1.png"/>
4. Add fields in bulk
<img alt="Form design: add fields in bulk" src="./open/bentity2.png"/>

### Operations
<img alt="Operations" src="./open/operation1.png"/>

### In-table computing
<img alt="In-table computing" src="./open/innercomputing1.png"/>

### Inter-table linkage
<img alt="Inter-table linkage" src="./open/intercomputing1.png"/>

### Page design
1. Running page
<img alt="Page design: running page" src="./open/presence1.png"/>
2. Design page
<img alt="Page design: design page" src="./open/presence2.png"/>

### Workflow design
1. Workflow design 1
<img alt="Workflow design 1" src="./open/workflow1.png"/>
2. Workflow design 2
<img alt="Workflow design 2" src="./open/workflow2.png"/>

### Dashboard
1. Dashboard design
<img alt="Dashboard design" src="./open/dashboard1.png"/>
2. Dashboard in use
<img alt="Dashboard in use" src="./open/dashboard2.png"/>


### Online runtime upgrade
1. Step 1: choose a version
<img alt="Online runtime upgrade: step 1: choose a version" src="./open/runtime-update1.png"/>
2. Step 2: choose a download site
<img alt="Online runtime upgrade: step 2: choose a download site" src="./open/runtime-update2.png"/>
3. Step 3: download and upgrade
<img alt="Online runtime upgrade: step 3: download and upgrade" src="./open/runtime-update3.png"/>
4. Step 4: upgrade complete
<img alt="Online runtime upgrade: step 4: upgrade complete" src="./open/runtime-update4.png"/>

### Export application package
1. Export application package 1
<img alt="Export application package 1" src="./open/export-package1.png"/>
2. Export application package 2
<img alt="Export application package 2" src="./open/export-package2.png"/>

### Import application package
1. Step 1: upload
<img alt="Import application package: upload" src="./open/package-import1.png"/>
2. Step 2: run the import
<img alt="Import application package: run the import" src="./open/package-import2.png"/>
3. Step 3: finish
<img alt="Import application package: finish" src="./open/package-import3.png"/>
