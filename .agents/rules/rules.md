---
trigger: always_on
glob: "**/*.cs"
description: Nguyen tac SOLID, OOP va Performance/Caching cho du an Unity C#
---

# SOLID Principles

## S - Single Responsibility Principle (SRP)
- Moi MonoBehaviour chi dam nhan **mot nhiem vu duy nhat**.
- Tach biet ro: Input, Movement, Combat, Animation, UI la cac script rieng.
- Khong nhet logic UI vao script gameplay va nguoc lai.
- Neu mot class co hon 200 dong, can xem xet tach nho.

## O - Open/Closed Principle (OCP)
- Thiet ke de **mo rong** (them class moi) thay vi **sua doi** class cu.
- Su dung `abstract class` hoac `interface` cho cac he thong co the mo rong (vu khi, skill, enemy AI).
- Uu tien Strategy Pattern hoac ScriptableObject de cau hinh hanh vi thay vi if/else dai.

## L - Liskov Substitution Principle (LSP)
- Class con phai thay the duoc class cha ma khong lam hong logic.
- Khong override method cua class cha de lam dieu hoan toan khac voi y dinh ban dau.
- Neu class con can bo qua hanh vi cua class cha, do la dau hieu thiet ke sai -- can refactor.

## I - Interface Segregation Principle (ISP)
- Tao nhieu interface nho, cu the thay vi mot interface lon.
- Vi du: tach `IDamageable`, `IHealable`, `IInteractable` thay vi gom tat ca vao `IEntity`.
- MonoBehaviour chi implement cac interface ma no that su can.

## D - Dependency Inversion Principle (DIP)
- Cac module cap cao khong phu thuoc truc tiep vao module cap thap, ca hai phu thuoc vao abstraction.
- Su dung interface hoac event de giao tiep giua cac he thong.
- Tranh reference truc tiep giua cac script khong lien quan (vi du: EnemyAI khong nen biet truc tiep ve UIManager).

---

# OOP Conventions

## Encapsulation
- Mac dinh tat ca field la `private`. Chi dung `public` khi that su can thiet.
- Su dung `[SerializeField]` de hien thi private field trong Inspector thay vi dung `public`.
- Su dung property (get/set) khi can kiem soat truy cap tu ben ngoai.

## Naming Conventions
- **Class / Struct / Enum**: PascalCase (`PlayerController`, `DamageType`).
- **Public method / Property**: PascalCase (`TakeDamage()`, `CurrentHealth`).
- **Private field**: camelCase voi prefix hoac khong (`health`, `_health`, `moveSpeed`).
- **Constant**: PascalCase hoac UPPER_SNAKE (`MaxHealth`, `MAX_HEALTH`).
- **Tham so / Bien cuc bo**: camelCase (`damageAmount`, `targetPos`).
- **Boolean**: dat ten dang cau hoi (`isAlive`, `hasKey`, `canMove`).

## Composition over Inheritance
- Uu tien to hop (composition) hon ke thua (inheritance) khi co the.
- Su dung Component pattern cua Unity: gom nhieu MonoBehaviour nho thay vi mot class ke thua sau.
- Chi ke thua khi co quan he "is-a" ro rang (vi du: `FireSpell : BaseSpell`).

## Access Modifiers
- Thu tu khai bao trong class:
  1. Constants va static fields
  2. Serialized private fields (`[SerializeField]`)
  3. Private fields
  4. Public properties
  5. Unity lifecycle methods (Awake, Start, Update, FixedUpdate...)
  6. Public methods
  7. Private methods

---

# Performance va Caching

## Caching bat buoc
- **KHONG BAO GIO** goi `GetComponent<T>()` trong `Update()`, `FixedUpdate()`, hoac `LateUpdate()`.
  Cache ket qua trong `Awake()` hoac `Start()`.
- **KHONG BAO GIO** goi `GameObject.Find()`, `FindObjectOfType()`, `FindObjectsByType()` trong vong lap hoac Update.
  Cache reference trong Awake/Start, hoac tot hon la dung `[SerializeField]` keo tha trong Inspector.
- Cache ket qua cua `Camera.main` -- no goi `FindGameObjectWithTag("MainCamera")` moi lan.
- Cache gia tri `Transform` neu truy cap nhieu lan trong cung mot frame.

## String Hashing cho Animator
- Su dung `Animator.StringToHash()` de tao hash ID thay vi truyen string truc tiep.
  ```csharp
  // Xau -- tao garbage moi frame
  animator.SetFloat("Speed", value);

  // Tot -- cache hash mot lan
  static readonly int SpeedHash = Animator.StringToHash("Speed");
  animator.SetFloat(SpeedHash, value);
  ```

## Tranh Garbage Collection (GC Alloc)
- Khong tao `new` object (class, List, array, string) trong Update/FixedUpdate.
- Su dung `StringBuilder` thay vi noi chuoi bang `+` khi lap nhieu lan.
- Uu tien `struct` hon `class` cho du lieu nho, tam thoi (Vector, data truyen qua method).
- Su dung `CompareTag("tag")` thay vi `gameObject.tag == "tag"` (tranh alloc string).
- Dung `NonAlloc` cho Physics query:
  ```csharp
  // Xau -- alloc moi lan
  Collider2D[] hits = Physics2D.OverlapCircleAll(pos, radius);

  // Tot -- khong alloc
  Collider2D[] results = new Collider2D[10]; // cache
  int count = Physics2D.OverlapCircleNonAlloc(pos, radius, results);
  ```

## Object Pooling
- Su dung Object Pool cho cac object sinh/huy thuong xuyen: dan, hieu ung, enemy.
- Khong goi `Instantiate()` / `Destroy()` trong gameplay loop neu co the tranh.
- Su dung `UnityEngine.Pool.ObjectPool<T>` (Unity 2021+) hoac tu viet pool.

## Coroutine va Async
- Cache `WaitForSeconds` thay vi `new WaitForSeconds()` moi lan:
  ```csharp
  // Xau
  yield return new WaitForSeconds(1f);

  // Tot
  static readonly WaitForSeconds Wait1s = new WaitForSeconds(1f);
  yield return Wait1s;
  ```
- Khong dung `StartCoroutine` moi frame. Dung mot coroutine chay lien tuc neu can.

## Physics
- Dung `Time.fixedDeltaTime` trong `FixedUpdate`, `Time.deltaTime` trong `Update`.
- Giam so luong Raycast/OverlapCircle toi thieu can thiet.
- Su dung Layer Mask de gioi han doi tuong kiem tra va cham.
- Dat Rigidbody sang Kinematic neu object khong can bi anh huong boi luc vat ly.

