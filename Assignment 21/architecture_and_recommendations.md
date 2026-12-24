# Day 21 – Set 3: Healthcare Reporting – Cloud Cost and Containers

## 1. VM vs. Container Comparison & Recommendation (Task 1)

| Criteria | Virtual Machine (VM) | Container-Based (e.g., Azure Container Apps / AWS ECS Fargate) |
|---|---|---|
| **Idle cost (25–28 days/month)** | High — you pay for provisioned vCPU/RAM even when CPU is near 0%. | Very low — supports **scale-to-zero** or minimal baseline replicas when idle. |
| **Startup & scaling speed** | Slow (minutes to boot OS + runtime). | Fast (seconds to pull/start lightweight container images). |
| **Patching & operations** | High — team manages OS patching, drivers, and hardening. | Low — base image updates and managed serverless container runtime. |
| **Portability** | Tied to VM image formats and OS configuration. | Identical Docker image runs locally (`docker compose`), in CI, and in the cloud. |

**Recommendation:** Use a **container-based deployment on serverless containers** (Azure Container Apps or AWS ECS on Fargate). Because the healthcare reporting workload spikes heavily only at month-end and sits idle the rest of the month, paying for always-on VMs wastes budget. Containers spin up in seconds, scale cleanly during the month-end batch window, and scale back down when idle.

---

## 2. Cloud Architecture Diagram on Azure (Task 2)

```text
+-------------------------------------------------------------------------+
|                           Azure Private VNet                            |
|                                                                         |
|  [Scheduler / Trigger]          [Compute: Azure Container Apps]         |
|  Month-End Timer / HTTP  --->   Healthcare Reporting Service (.NET 10)  |
|                                 Auto-scale: 0..N replicas               |
|                                       |                    |            |
|                     Private Endpoint  |                    | Private    |
|                                       v                    | Endpoint   |
|                        +----------------------------+      |            |
|                        | Database: SQL Server 2025  |      v            |
|                        | (Azure SQL / SQL on VM)    |  +--------------+ |
|                        +----------------------------+  | Azure Blob   | |
|                                                        | Storage      | |
|                                                        | (PDF/CSV     | |
|                                                        |  Reports)    | |
|                                                        +--------------+ |
+-------------------------------------------------------------------------+
                                        |
                                        v
                     +-------------------------------------+
                     | Monitoring & Observability          |
                     | Azure Monitor + Application Insights|
                     | (Logs, Metrics, Alerts, Auto-scale) |
                     +-------------------------------------+
```

---

## 3. Public vs. Private vs. Hybrid Cloud (Task 3)

- **Public Cloud:** Infrastructure is owned and operated by a cloud provider (Azure/AWS) and shared logically across tenants. Best for elastic, bursty compute, pay-as-you-go pricing, and zero hardware capex.
- **Private Cloud:** Dedicated infrastructure for a single organization (on-premises or hosted). Offers maximum control and physical isolation, but carries high upfront hardware cost and slow capacity expansion.
- **Hybrid Cloud:** Connects on-premises/private infrastructure with public cloud services over encrypted private links (e.g., Azure ExpressRoute / AWS Direct Connect).

**Best Fit for This Healthcare Data:** **Hybrid Cloud** (or tightly secured Public Cloud with Private Endpoints/CMK encryption if regulations allow). Keeping highly sensitive patient-identifiable records (PHI/PII) inside a private/on-premises database or regulated VPC satisfies strict compliance and data-residency requirements, while bursting the stateless month-end report-generation containers into the public cloud captures elasticity and cost savings.

---

## 4. Qualitative Cost Impact of Auto-Scaling (Task 5)

With a month-end spike pattern (e.g., heavy load for **2–3 days** and idle for **27–28 days**):
- **Fixed Capacity (No Auto-Scaling):** You must size for the month-end peak 24×7, meaning you overpay for unused CPU and RAM roughly **90% of the month**.
- **Auto-Scaling (Containers + Scale-to-Zero):**
  - **Days 1–27 (Idle):** 0 or 1 minimal replica runs, keeping compute cost near zero.
  - **Days 28–30 (Month-End Peak):** Replicas automatically scale out to finish all reports inside the SLA window, then scale right back down once the queue drains.
  - **Result:** Compute bills closely track *actual report-generation demand* rather than peak capacity, while Blob Storage lifecycle policies (Hot → Cool → Archive) further reduce long-term retention costs for old PDF/CSV reports.
