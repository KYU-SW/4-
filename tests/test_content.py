"""Offline content-contract tests. These are NOT Android UI or clinical validation tests."""
import copy
import json
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
DATA = json.loads((ROOT / 'data/medicalDevices.json').read_text(encoding='utf-8'))
EXPECTED = {'bp', 'ecg', 'spo2', 'infusion_pump', 'ventilator'}
SECTIONS = ['[판단 근거]', '[사용 전 확인]', '[오류 대응 절차]', '[주의사항]', '[교육용 안내]']

def validate(data):
    if set(data) != EXPECTED:
        raise ValueError('Exactly five device keys are required')
    for device_id, device in data.items():
        if not isinstance(device.get('name'), str) or not device['name'].strip():
            raise ValueError(device_id + ': missing name')
        errors = device.get('errors', {})
        if len(errors) != 4:
            raise ValueError(device_id + ': exactly four errors required')
        names = []
        for error in errors.values():
            for field in ('errorName', 'situation', 'solution'):
                if not isinstance(error.get(field), str) or not error[field].strip():
                    raise ValueError(device_id + ': missing ' + field)
            names.append(error['errorName'].strip())
            if error['errorName'] in error['situation']:
                raise ValueError(device_id + ': exact answer appears in question')
            if not all(section in error['solution'] for section in SECTIONS):
                raise ValueError(device_id + ': missing guide section')
            if not ('참고' in error['solution'] or 'https://' in error['solution']):
                raise ValueError(device_id + ': missing reference')
        if len(set(names)) != 4:
            raise ValueError(device_id + ': duplicate answer')
    return True

class ContentTests(unittest.TestCase):
    def test_dataset(self): self.assertTrue(validate(DATA))
    def test_total(self): self.assertEqual(sum(len(d['errors']) for d in DATA.values()), 20)
    def test_same_device_options(self):
        for device in DATA.values():
            names = {e['errorName'] for e in device['errors'].values()}
            for correct in names:
                self.assertEqual(len(names - {correct}), 3)
    def test_missing_device(self):
        data = copy.deepcopy(DATA); del data['bp']
        with self.assertRaises(ValueError): validate(data)
    def test_duplicate_answer(self):
        data = copy.deepcopy(DATA); a,b,*_ = data['bp']['errors'].values(); b['errorName'] = a['errorName']
        with self.assertRaises(ValueError): validate(data)
    def test_missing_solution(self):
        data = copy.deepcopy(DATA); next(iter(data['bp']['errors'].values()))['solution'] = ''
        with self.assertRaises(ValueError): validate(data)
    def test_answer_leak(self):
        data = copy.deepcopy(DATA); e = next(iter(data['bp']['errors'].values())); e['situation'] += e['errorName']
        with self.assertRaises(ValueError): validate(data)
    def test_missing_guide_section(self):
        data = copy.deepcopy(DATA); e = next(iter(data['bp']['errors'].values())); e['solution'] = e['solution'].replace('[주의사항]', '')
        with self.assertRaises(ValueError): validate(data)

if __name__ == '__main__': unittest.main()
