# 문항별 근거 및 검수 기록

대상: `data/medicalDevices.json`의 20문항. 기존 교육용 자료에 추가하여 평가 근거를 보강한 문헌을 아래에 명시한다. 인용은 원문 전체를 복제하지 않고 적용되는 안전 원리만 요약했다. 모델별 자료는 예시 장비의 참고 자료이며 앱의 모든 기기에 그대로 적용할 수 없다.

## 출처 목록
| ID | 자료 / 모델 | 확인할 부분 |
|---|---|---|
| B1 | [AHA, Home Blood Pressure Monitoring](https://www.heart.org/en/health-topics/high-blood-pressure/understanding-blood-pressure-readings/monitoring-your-blood-pressure-at-home) | 커프 크기, 안정 및 팔 자세 |
| B2 | [OMRON BP7250 Instruction Manual](https://omronhealthcare.com/storage/pdfs/5-series-wireless-upper-arm-blood-pressure-monitor-bp7250-im-en_3608778-6j.pdf) | §2 사용 준비 및 §7 Error Messages and Troubleshooting, 인쇄면 35–39 |
| E1 | [Philips IntelliVue 6100/6300/6500 Quick Guide, R.0](https://www.documents.philips.com/assets/Instruction%20for%20Use/20250114/fce57928b8c340889a53b26500e4795c.pdf?feed=ifu_docs_feed) | p.1 측정 연결과 피부 준비, 경보 안내 |
| E2 | [Pérez-Riera et al., Main artifacts in electrocardiography (2018)](https://doi.org/10.1111/anec.12494) | ECG 잡음 및 전기적 간섭·떨림 |
| E3 | [HEARTe, 3 and 5 Lead ECG](https://www.chsselearning.org.uk/hearte/9-cardiac-investigations/electrocardiography/3-and-5-lead-ecg/) | 기존 전극 부착 교육 참고 자료 |
| S1 | [FDA, Pulse Oximeters](https://www.fda.gov/medical-devices/products-and-medical-procedures/pulse-oximeters) | 측정 한계와 혈류 등 영향 요인 |
| S2 | [Philips, Addressing SpO2 sensor accuracy](https://www.usa.philips.com/healthcare/clinical-article/addressing-spo2-sensor-accuracy) | 외부광, 움직임, 저관류 |
| S3 | [Jubran, Pulse oximetry (2015)](https://doi.org/10.1186/s13054-015-0984-8) | 측정 원리 및 한계 |
| I1 | [FDA, Infusion Pump Risk Reduction Strategies for Clinicians](https://www.fda.gov/medical-devices/infusion-pumps/infusion-pump-risk-reduction-strategies-clinicians) | 설정 확인·이중 확인·보고 |
| I2 | [B. Braun Infusomat Space Quick Reference Guide](https://www.bbraunusa.com/content/dam/b-braun/us/website/company/collaborative-care/euniversity-/Infusomat%20Space%20SWU%20Quick%20Reference%20Guide.pdf) | Red alarms and troubleshooting, 인쇄면 13–14 |
| I3 | [FDA, Examples of Reported Infusion Pump Problems](https://www.fda.gov/medical-devices/infusion-pumps/examples-reported-infusion-pump-problems) | 폐색, 공기, 배터리 경보 사례 |
| V1 | [Hamilton Medical HAMILTON-C1 Operator's Manual, SW 3.1.x](https://www.hamilton-medical.com/dam/jcr%3Ab421b952-5dd5-4eb0-93e3-b3050742fd67/HAMILTON-C1-C1-neo_ops-manual_v3.1.x_en_usa_10103177.04.pdf) | Ch.9 Responding to alarms, 특히 인쇄면 231 이후의 경보별 점검 |
| V2 | [Mechanical Ventilator Alarms, Tracheostomy Education](https://tracheostomyeducation.com/mechanical-ventilator-alarms/) | 기존 교육 참고 자료 |

## 오류 유형과 근거의 연결
| 문항 ID | 오류명 | 출처 | 근거 및 범위 |
|---|---|---|---|
| `bp/cuff` | 커프 및 공기압 계통 이상 | B1, B2 | 공기압 형성 실패·커프 연결 점검 |
| `bp/motion` | 측정 중 움직임에 의한 신호 오류 | B1, B2 | 움직임과 대화로 인한 측정 실패 |
| `bp/power` | 배터리 전원 이상 | B2 | 배터리 표시 및 전원 확인; 부하 시 전원 차단은 모의 사례 |
| `bp/posture` | 측정 자세에 따른 오차 | B1, B2 | 팔을 심장 높이에서 지지하는 측정 자세 |
| `ecg/electrode_off` | 전극 접촉 불량 또는 탈락 | E1, E3 | 피부 접촉 및 전극 부착 확인 |
| `ecg/movement` | 근육 활동에 의한 잡음 | E2 | 근육 활동과 파형 잡음의 관련성 |
| `ecg/cable` | 유도선 또는 케이블 이상 | E1, E2 | 신호선 연결과 부품 점검; 교체 실험은 모의 상황 |
| `ecg/interference` | 전원 주파수에 의한 전기적 간섭 | E2 | 규칙적 전기 간섭과 신호 품질 |
| `spo2/sensor` | 센서 접촉 및 위치 이상 | E1, S3 | 센서 부착 및 신호 품질 확인 |
| `spo2/perfusion` | 말초 관류 저하 | S1, S2, S3 | 말초 혈류 저하와 측정 한계 |
| `spo2/light` | 외부광 간섭 | S2, S3 | 외부광 간섭 |
| `spo2/motion` | 움직임에 의한 측정 잡음 | S2, S3 | 움직임에 따른 신호 잡음 |
| `infusion_pump/occlusion` | 수액 라인 폐색 | I1, I2, I3 | 폐색 경보와 라인 상태 확인 |
| `infusion_pump/air` | 수액 라인 내 공기 감지 | I2, I3 | 공기 감지 경보; 환자 연결 상태에서 학생 임의 조작 금지 |
| `infusion_pump/rate` | 주입속도 설정 불일치 | I1 | 처방과 설정값 확인, 필요 시 독립적 이중 확인; 반드시 자동 경보가 발생하는 것은 아님 |
| `infusion_pump/battery` | 배터리 전원 이상 | I2, I3 | 전원 상태 및 배터리 경보 |
| `ventilator/disconnect` | 호흡 회로 분리 | V1, V2 | 회로 분리와 환자 상태 확인 |
| `ventilator/leak` | 호흡 회로 누출 | V1, V2 | 회로 누출과 전달·호기량 불일치 |
| `ventilator/obstruction` | 호흡 회로 폐색 | V1, V2 | 압력 상승 및 폐색 가능성; 단일 신호로 확정 금지 |
| `ventilator/oxygen` | 산소 공급 계통 이상 | V1 | 산소 공급 계통 경보; 모델별 경보와 설정은 별도 확인 |

## 검수 상태 (2026-12-05)
- 20문항 JSON의 필수 필드, 동일 기기별 고유 정답 4개, 해설의 5개 구획, 출처 표시, 정답 전문의 문제 내 노출 여부를 자동 검사했다. 8개 자동 테스트 통과. 이는 임상적 정확성 검증이 아니다.
- 자료 연결은 이번 제출 보완을 위해 작성한 문헌 기반 초안 검토이다. 공식 PDF 3건은 검색/텍스트 확인은 가능했으나 페이지 이미지 접근이 제한되었다. Philips Quick Guide p.1은 페이지 이미지로 확인했다. 매뉴얼 전체 검토나 전문 의료인 승인으로 간주하지 않는다.
- 전문 검수 요청 항목: 각 문항의 단일 최선답, 유사한 오답의 타당성, 제조사별 차이, 고위험 장비의 환자 안전 및 임의 조작 금지, 참고 문헌 일치 여부.
- 검수자 성명/역할, 날짜, 수정 전후 및 승인 여부는 실제 검수 후 아래 표에 추가한다.

| 문항 ID | 검수자/역할 | 날짜 | 발견 사항 및 수정 | 승인 여부 |
|---|---|---|---|---|
| 20문항 전체 | 미정 | 미실시 | 전문 검수 대기 | 미승인 |
