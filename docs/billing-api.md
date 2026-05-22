# Billing 接口文档

> Base URL: `/api/billing`
> 所有接口需携带 JWT 认证：`Authorization: Bearer <token>`

---

## 目录

- [1. 分页查询应收/应付账单](#1-分页查询应收应付账单)
- [2. 创建或修改应收/应付账单](#2-创建或修改应收应付账单)
- [3. 批量删除应收/应付账单](#3-批量删除应收应付账单)

---

## 1. 分页查询应收/应付账单

**GET** `/api/billing/query-page`

### 请求参数（Query String）

| 参数 | 类型 | 必填 | 说明 |
|------|------|:----:|------|
| `shpPk` | string | ✅ | Shipment 的 PK |
| `chargeType` | string | ✅ | 费用类型：`AP`（应付）/ `AR`（应收） |
| `SkipCount` | int | — | 跳过条数，默认 `0` |
| `MaxResultCount` | int | — | 每页条数，默认 `10` |
| `Sorting` | string | — | 排序，包含 `DESC` 则倒序，否则正序 |

### 请求示例

```
GET /api/billing/query-page?shpPk=abc-123&chargeType=AR&SkipCount=0&MaxResultCount=20
```

### 响应示例

```json
{
  "data": {
    "totalCount": 50,
    "items": [
      {
        "pk": "xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx",
        "jch_job": "JOB-001",
        "jch_branch": "BJ01",
        "jch_charge_code": "FRT",
        "jch_charge_desc": "Freight Charge",
        "jch_line_type": "AR",
        "jch_cost_currency": "USD",
        "jch_ts_cost_amt": "100.00",
        "jch_sell_currency": "USD",
        "jch_ts_sell_amt": "150.00"
      }
    ]
  }
}
```

### 响应字段说明

| 字段 | 类型 | 说明 |
|------|------|------|
| `totalCount` | int | 总条数 |
| `items` | array | 当前页数据列表，每项字段见 [charge 对象字段](#charge-对象完整字段) |

---

## 2. 创建或修改应收/应付账单

**POST** `/api/billing/create-or-update`

> **核心规则**：`charges` 列表中，**`pk` 为空（或不传）→ 新增**，**`pk` 有值 → 修改**。同一请求可同时混合新增和修改。

### 请求 Body（JSON）

```json
{
  "shp_pk": "shipment的pk",
  "charges": [
    {
      "jch_charge_code": "FRT",
      "jch_charge_desc": "Freight Charge",
      "jch_line_type": "AR",
      "jch_sell_currency": "USD",
      "jch_ts_sell_amt": "200.00"
    },
    {
      "pk": "xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx",
      "jch_charge_code": "FRT",
      "jch_charge_desc": "Freight Charge - Updated",
      "jch_line_type": "AR",
      "jch_sell_currency": "CNY",
      "jch_ts_sell_amt": "300.00"
    }
  ]
}
```

### 请求字段说明

| 字段 | 类型 | 必填 | 说明 |
|------|------|:----:|------|
| `shp_pk` | string | ✅ | Shipment 的 PK |
| `charges` | array | ✅ | charge 列表，可同时包含新增和修改项 |

### charges 子项字段说明

| 字段 | 类型 | 说明 |
|------|------|------|
| `pk` | string | **为空 = 新增；有值 = 修改**（传已有记录的 pk） |
| `jch_charge_code` | string | 费用代码 |
| `jch_charge_desc` | string | 费用描述 |
| `jch_line_type` | string | 行类型：`AP` / `AR` |
| `jch_charge_type` | string | 费用类型 |
| `jch_cost_account` | string | 成本科目 |
| `jch_cost_currency` | string | 成本币种 |
| `jch_ts_cost_amt` | string | 成本金额 |
| `jch_ts_cost_ex_rate` | string | 成本汇率 |
| `jch_home_cost_amt` | string | 本位币成本金额 |
| `jch_at_cost_gst_rate` | string | 成本 GST 税率 |
| `jch_ts_cost_gst_amt` | string | 成本 GST 金额 |
| `jch_aw_cost_wht_rate` | string | 成本 WHT 税率 |
| `jch_ts_cost_wht_amt` | string | 成本 WHT 金额 |
| `jch_estimated_cost` | string | 预估成本 |
| `jch_sell_account` | string | 销售科目 |
| `jch_sell_currency` | string | 销售币种 |
| `jch_ts_sell_amt` | string | 销售金额 |
| `jch_ts_sell_ex_rate` | string | 销售汇率 |
| `jch_home_sell_amt` | string | 本位币销售金额 |
| `jch_at_sell_gst_rate` | string | 销售 GST 税率 |
| `jch_aw_sell_wht_rate` | string | 销售 WHT 税率 |
| `jch_ts_sell_wht_amt` | string | 销售 WHT 金额 |
| `jch_estimated_revenue` | string | 预估收入 |
| `jch_sell_invoice_address` | string | 销售发票地址 |
| `jch_sell_invoice_contact` | string | 销售发票联系人 |
| `jch_sell_invoice_currency` | string | 销售发票币种 |
| `jch_invoice_type` | string | 发票类型 |
| `jch_cost_reference` | string | 成本参考号 |
| `jch_sell_reference` | string | 销售参考号 |
| `jch_order_reference` | string | 订单参考号 |
| `jch_ap_invoice_num` | string | AP 发票号 |
| `jch_ap_invoice_date` | string | AP 发票日期 |
| `jch_payment_date` | string | 付款日期 |
| `jch_payment_type` | string | 付款方式 |
| `jch_cheque_no` | string | 支票号 |
| `jch_display_sequence` | string | 显示顺序 |
| `jch_op_product` | string | 产品 |
| `jch_product_quantity` | string | 产品数量 |
| `jch_is_included_in_profit_share` | string | 是否计入利润分成 |
| `jch_margin_percentage` | string | 利润率百分比 |
| `jch_cost_tax_date` | string | 成本税务日期 |
| `jch_sell_tax_date` | string | 销售税务日期 |
| `jch_cost_supply_type` | string | 成本供应类型 |
| `jch_sell_supply_type` | string | 销售供应类型 |
| `jch_is_ap_cash_advance` | string | 是否 AP 预付款 |
| `jch_is_ar_cash_advance` | string | 是否 AR 预付款 |
| `jch_is_spot_cost` | string | 是否即期成本 |

> 所有字段均为可选。修改时传入的字段值将完整覆盖旧记录（后端实现为逻辑删除旧记录 + 插入新记录）。

### 响应示例

```json
{
  "data": {
    "changeLogs": [
      {
        "pk": "新生成的-pk-aaaa",
        "action": "Create",
        "changes": []
      },
      {
        "pk": "新生成的-pk-bbbb",
        "action": "Update",
        "changes": [
          {
            "fieldName": "jch_charge_desc",
            "oldValue": "Freight Charge",
            "newValue": "Freight Charge - Updated"
          },
          {
            "fieldName": "jch_sell_currency",
            "oldValue": "USD",
            "newValue": "CNY"
          },
          {
            "fieldName": "jch_ts_sell_amt",
            "oldValue": "200.00",
            "newValue": "300.00"
          }
        ]
      }
    ]
  }
}
```

### 响应字段说明

| 字段 | 类型 | 说明 |
|------|------|------|
| `changeLogs` | array | 每条 charge 的处理结果，顺序与请求的 `charges` 列表对应 |
| `changeLogs[].pk` | string | **新记录的 PK**（新增和修改均会生成新 pk，前端需更新本地状态） |
| `changeLogs[].action` | string | `Create` = 新增，`Update` = 修改 |
| `changeLogs[].changes` | array | 变更字段列表（仅 `Update` 有值，`Create` 返回空数组） |
| `changeLogs[].changes[].fieldName` | string | 变更的字段名 |
| `changeLogs[].changes[].oldValue` | string | 修改前的值 |
| `changeLogs[].changes[].newValue` | string | 修改后的值 |

> ⚠️ **注意**：修改操作底层实现是"逻辑删除旧记录 + 插入新记录"，因此**修改后 pk 会变化**。前端收到响应后需用 `changeLogs[].pk` 更新本地数据中对应项的 pk。

---

## 3. 批量删除应收/应付账单

**POST** `/api/billing/delete`

### 请求 Body（JSON）

```json
["1001", "1002", "1003"]
```

> 传入的是记录的数字 `Id`（字符串形式），**不是 `pk`**。

### 响应

HTTP `200`，无返回数据。

---

## charge 对象完整字段

以下为查询接口（`query-page`）返回的 charge 对象完整字段列表，供参考：

| 字段名 | 说明 |
|--------|------|
| `pk` | 记录主键（GUID） |
| `jch_job` | 关联 Job PK |
| `jch_department` | 部门 |
| `jch_branch` | 分公司 |
| `jch_company` | 公司 |
| `jch_charge_code` | 费用代码 |
| `jch_charge_desc` | 费用描述 |
| `jch_line_type` | 行类型（`AP` / `AR`） |
| `jch_charge_type` | 费用类型 |
| `jch_cost_currency` | 成本币种 |
| `jch_ts_cost_amt` | 成本金额 |
| `jch_ts_cost_ex_rate` | 成本汇率 |
| `jch_home_cost_amt` | 本位币成本金额 |
| `jch_at_cost_gst_rate` | 成本 GST 税率 |
| `jch_ts_cost_gst_amt` | 成本 GST 金额 |
| `jch_aw_cost_wht_rate` | 成本 WHT 税率 |
| `jch_ts_cost_wht_amt` | 成本 WHT 金额 |
| `jch_estimated_cost` | 预估成本 |
| `jch_ap_line_posting_status` | AP 过账状态 |
| `jch_ap_invoice_num` | AP 发票号 |
| `jch_ap_invoice_date` | AP 发票日期 |
| `jch_payment_date` | 付款日期 |
| `jch_payment_type` | 付款方式 |
| `jch_cheque_no` | 支票号 |
| `jch_sell_currency` | 销售币种 |
| `jch_ts_sell_amt` | 销售金额 |
| `jch_ts_sell_ex_rate` | 销售汇率 |
| `jch_home_sell_amt` | 本位币销售金额 |
| `jch_at_sell_gst_rate` | 销售 GST 税率 |
| `jch_aw_sell_wht_rate` | 销售 WHT 税率 |
| `jch_ts_sell_wht_amt` | 销售 WHT 金额 |
| `jch_estimated_revenue` | 预估收入 |
| `jch_ar_line_posting_status` | AR 过账状态 |
| `jch_sell_invoice_address` | 销售发票地址 |
| `jch_sell_invoice_contact` | 销售发票联系人 |
| `jch_sell_invoice_currency` | 销售发票币种 |
| `jch_invoice_type` | 发票类型 |
| `jch_cost_reference` | 成本参考号 |
| `jch_sell_reference` | 销售参考号 |
| `jch_order_reference` | 订单参考号 |
| `jch_display_sequence` | 显示顺序 |
| `jch_op_product` | 产品 |
| `jch_product_quantity` | 产品数量 |
| `jch_margin_percentage` | 利润率百分比 |
| `jch_is_included_in_profit_share` | 是否计入利润分成 |
| `jch_cost_tax_date` | 成本税务日期 |
| `jch_sell_tax_date` | 销售税务日期 |
| `jch_cost_supply_type` | 成本供应类型 |
| `jch_sell_supply_type` | 销售供应类型 |
| `jch_is_ap_cash_advance` | 是否 AP 预付款 |
| `jch_is_ar_cash_advance` | 是否 AR 预付款 |
| `jch_is_spot_cost` | 是否即期成本 |
| `jch_create_time_utc` | 创建时间（UTC） |
| `jch_create_user` | 创建人 |
| `jch_last_edit_time_utc` | 最后修改时间（UTC） |
| `jch_last_edit_user` | 最后修改人 |
