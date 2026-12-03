---
paths:
  - "Assets/01_Script/InGame/**"
  - "Assets/01_Script/UI/**"
---

## 인게임 구조

- 타격 흐름: Clicker(수동) 또는 AutoClicker(오리)가 Capybara.Hit(damage, hitPosition, clickType)을 부른다. Hit은 ClickInfo를 만들고 GameManager.AddGold로 골드를 더한 뒤 FeedbackContainer.PlayAll(clickInfo)로 연출을 재생한다.
- Clicker는 Pointer.current의 손 뗌(wasReleasedThisFrame)을 받아 화면 좌표를 월드 좌표로 바꾸고 Physics2D.OverlapPoint로 Capybara를 찾는다. 대미지는 GameManager.ClickPower, 클릭 종류는 ClickType.Manul이다.
- AutoClicker는 Duck에 붙어 _interval 초마다 카피바라 위치를 GameManager.AutoPower로 때린다. 클릭 종류는 ClickType.Auto다.
- ClickInfo는 Damage, HitPosition, ClickType을 묶은 readonly struct다. 연출에 정보가 더 필요하면 ClickInfo에 더한다.
- 골드와 게임 데이터는 Capybara.Hit에서 GameManager로만 바꾼다. 연출 쪽에서는 바꾸지 않는다.
- 연출은 IFeedback(void Play(ClickInfo clickInfo)) 구현체 하나로 만들고 스크립트는 Assets/01_Script/InGame/Feedback에 둔다. Capybara의 루트나 자식에 붙이면 FeedbackContainer가 Awake에서 GetComponentsInChildren으로 모아 재생하므로 Capybara와 FeedbackContainer는 고치지 않는다. 새 피드백은 add-feedback 스킬로 만든다.
- 붙이는 자리: 스프라이트를 다루는 연출(FlashFeedback, ScaleFeedback)과 CameraShakeFeedback은 Capybara/Visual, 소리(SoundFeedback)는 Capybara/Sound, 무언가를 생성하는 연출(DamageFloaterFeedback, EffectFeedback)은 Capybara 루트나 새 자식에 둔다.
- 반복해서 생성하는 오브젝트(DamageFloater, 파티클 이펙트)는 LeanPool(Assets/Plugins/CW/LeanPool)의 LeanPool.Spawn과 LeanPool.Despawn으로 꺼내고 돌려보낸다. Instantiate와 Destroy를 쓰지 않는다. 풀에서 꺼낸 오브젝트는 이전 상태(알파, 크기, 남은 Tween과 입자)를 되돌리고 시작하며, 돌려보낼 때 남은 Tween을 끊는다.
- 생성하는 연출은 부모 없이 월드에 만든다. Capybara 아래에 두면 ScaleFeedback의 크기 연출에 끌려간다.
