# Vertex Animation Textures (VAT)

## 왜 사용하는가?
- **퍼포먼스 최적화**: VAT는 복잡한 애니메이션을 텍스처에 저장하여 GPU에서 빠르게 재생할 수 있게 해줍니다. 본 애니메이션보다 드로우콜과 CPU 부하가 적습니다.
- **대량 오브젝트 처리**: 많은 오브젝트가 동일한 VAT 데이터를 공유할 수 있어, 대규모 군중, 파티클, 환경 오브젝트 등에 적합합니다.
- **런타임 비용 감소**: 본/스켈레톤 계산이 필요 없으므로 모바일, VR 등 저사양 환경에서 유리합니다.

## 어떻게 작동하는가?

### 베이킹 단계
1. **메시 준비**: SkinnedMeshRenderer를 가진 3D 모델 (FBX, Prefab)
2. **샘플링**: 애니메이션 클립의 각 프레임마다 버텍스 위치를 추출
3. **텍스처 생성**:
   - 가로축(U): 버텍스 인덱스
   - 세로축(V): 애니메이션 프레임
   - 각 픽셀(RGB): 정규화된 버텍스 위치 [0, 1]
4. **메타데이터 저장**: VATData ScriptableObject에 범위(Bounds), 프레임 수, 지속시간 저장

### 재생 단계
1. **메시에 VATShader 적용**: 베이킹된 메시에 VAT 셰이더 머티리얼 할당
2. **VATPlayer 추가**: GameObject에 VATPlayer 컴포넌트 추가
3. **VATData 할당**: 베이킹된 VATData 에셋을 VATPlayer에 할당
4. **재생**: VATPlayer가 시간에 따라 VAT 텍스처를 샘플링하여 버텍스를 변형

## 주요 구성 요소

### VertexAnimationBakerWindow.cs
- **메뉴**: `Tools > Graphics > VertexAnimationBaker`
- **입력**: Mesh (FBX/Prefab), AnimationClip, SampleRate (10~60)
- **출력**: EXR 텍스처 + VATData ScriptableObject

### VertexAnimationBaker.cs
- 에디터 전용 스크립트 (`#if UNITY_EDITOR`)
- SkinnedMeshRenderer에서 각 프레임 포즈 베이킹
- RGBAHalf 텍스처로 정밀도 확보
- 정규화 및 바운드 계산

### VATPlayer.cs
- MonoBehaviour (런타임)
- 매 프레임 `_CurrentTime`을 셰이더에 전달
- 애니메이션 속도(Speed), 루프(Loop) 제어 지원

### VATShader.shader
- 버텍스 셰이더에서 VAT 텍스처 샘플링
- 현재 시간 기반 프레임 보간
- 위치 복원: `decodedPos = sampledRGB * (Max - Min) + Min`

## 사용법

### 1단계: VAT 베이킹
1. Unity 상단 메뉴에서 `Tools > Graphics > VertexAnimationBaker` 열기
2. **Mesh**: 애니메이션을 가진 FBX 또는 Prefab 선택
3. **Animation Clip**: 베이킹할 애니메이션 클립 선택
4. **Sample Rate**: 초당 샘플링 횟수 설정 (10~60, 높을수록 정확)
5. **Bake Animation** 버튼 클릭
6. 생성된 파일 확인:
   - `Assets/VertexAnimation/Generated/{MeshName}_{ClipName}_VAT.exr`
   - `Assets/VertexAnimation/Generated/{MeshName}_{ClipName}_VATData.asset`

### 2단계: 머티리얼 설정
1. 새 머티리얼 생성
2. Shader 설정: `VAT > VertexAnimationShader`
3. `VAT Position Texture` 필드에 베이킹된 EXR 텍스처 할당
4. (선택) `Main Tex` (알베도), `Color`, `Smoothness`, `Metallic` 조정

### 3단계: 런타임 설정
1. 애니메이션 재생할 GameObject 선택 (또는 새로 생성)
2. 메시 렌더러(MeshFilter + MeshRenderer)가 있는지 확인
3. **VATPlayer** 컴포넌트 추가: `Add Component > VATPlayer`
4. **VAT Data** 필드에 베이킹된 VATData 에셋 할당
5. (선택) Speed, Loop 옵션 조정
6. Play 모드에서 애니메이션 재생 확인

## 주의사항

### 요구사항
- 메시는 반드시 **SkinnedMeshRenderer**를 가져야 함 (일반 MeshRenderer는 불가)
- AnimationClip이 메시에 적용 가능해야 함

### 성능 고려사항
- **버텍스 수 많음**: 텍스처 해상도가 커짐 → 메모리 증가
  - 권장: 버텍스 5000 이하
- **높은 Sample Rate**: 더 정확하지만 베이킹 시간 및 텍스처 크기 증가
  - 권장: 30~40 fps

### 한계
- **위치만 저장**: 법선, 접선, UV 등은 저장 안 함
  - 대안: 법선을 별도 텍스처에 저장하거나 재계산 필요
- **메모리**: 큰 메시 + 긴 클립 = 매우 큰 텍스처
  - 대안: 클립을 나누거나 메시 최적화

## 예제 워크플로우

```
1. 3DGameKit의 Ellen 캐릭터 FBX 선택
2. EllenCombo1 애니메이션으로 VAT 베이킹 (Sample Rate 30)
3. 생성된 EXR + VATData 확인
4. 새 머티리얼에 VATShader + EXR 할당
5. 씬에 Quad 또는 Plane 생성
6. 머티리얼 할당, VATPlayer 추가
7. VATData 할당 후 Play
8. GPU에서 실시간 애니메이션 재생 ✓
```

## 문제 해결

### 애니메이션이 재생되지 않음
- VATData가 올바르게 할당되었는지 확인
- Renderer의 Material에 VAT Shader가 적용되었는지 확인
- VATPlayer의 Speed가 0이 아닌지 확인

### 이상한 메시 변형
- Sample Rate가 너무 낮은지 확인 (최소 20 이상 권장)
- 메시가 정확한 SkinnedMeshRenderer를 사용하는지 확인

### 베이킹 실패
- 메시가 SkinnedMeshRenderer를 가지고 있는지 확인
- AnimationClip이 메시와 호환되는지 확인 (보너 이름 일치 필요)

---

자세한 기술 정보는 각 스크립트의 주석을 참고하세요.