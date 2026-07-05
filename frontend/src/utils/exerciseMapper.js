import PsychologyWriteFiveObjects from '../components/Patient/exercises/PsychologyWriteFiveObjects';
import PsychologySelectMoodOfDay from '../components/Patient/exercises/PsychologySelectMoodOfDay';
import PsychologyFreeTextResponse from '../components/Patient/exercises/PsychologyFreeTextResponse';
import PsychologyWriteFiveKeywords from '../components/Patient/exercises/PsychologyWriteFiveKeywords';
import PsychologyAnswerSleepQuestions from '../components/Patient/exercises/PsychologyAnswerSleepQuestions';
import PsychologyGratitudeDiary from '../components/Patient/exercises/PsychologyGratitudeDiary';
import PsychologyIdentifyEmotion from '../components/Patient/exercises/PsychologyIdentifyEmotion';
import SpeechBlowCandles from '../components/Patient/exercises/SpeechBlowCandles';
import SpeechDiaphragmaticBreathing from '../components/Patient/exercises/SpeechDiaphragmaticBreathing';
import SpeechFacialPraxis from '../components/Patient/exercises/SpeechFacialPraxis';
import SpeechRepeatWords from '../components/Patient/exercises/SpeechRepeatWords';
import SpeechTonguePalatePress from '../components/Patient/exercises/SpeechTonguePalatePress';
import SpeechAnimalSounds from '../components/Patient/exercises/SpeechAnimalSounds';
import SpeechNameObjects from '../components/Patient/exercises/SpeechNameObjects';
import SpeechCompleteSentences from '../components/Patient/exercises/SpeechCompleteSentences';
import SpeechTongueTwisters from '../components/Patient/exercises/SpeechTongueTwisters';
import KinesiologyKneeFlexExtension from '../components/Patient/exercises/KinesiologyKneeFlexExtension';
import KinesiologyLegRaise from '../components/Patient/exercises/KinesiologyLegRaise';
import KinesiologyGluteBridge from '../components/Patient/exercises/KinesiologyGluteBridge';
import KinesiologyQuadricepsIsometric from '../components/Patient/exercises/KinesiologyQuadricepsIsometric';
import KinesiologyAssistedSquat from '../components/Patient/exercises/KinesiologyAssistedSquat';
import KinesiologyModifiedPlank from '../components/Patient/exercises/KinesiologyModifiedPlank';
import KinesiologyTipToeHeelWalk from '../components/Patient/exercises/KinesiologyTipToeHeelWalk';
import KinesiologyShoulderExternalRotation from '../components/Patient/exercises/KinesiologyShoulderExternalRotation';
import OTButtonFastening from '../components/Patient/exercises/OTButtonFastening';
import OTCupTower from '../components/Patient/exercises/OTCupTower';
import OTTransferGrains from '../components/Patient/exercises/OTTransferGrains';
import OTFoldClothes from '../components/Patient/exercises/OTFoldClothes';
import OTOpenCloseJars from '../components/Patient/exercises/OTOpenCloseJars';
import OTTieShoelaces from '../components/Patient/exercises/OTTieShoelaces';
import OTCutFigures from '../components/Patient/exercises/OTCutFigures';

const registryByType = {
  write_objects: { component: PsychologyWriteFiveObjects, title: 'Escribir 5 objetos', points: 15 },
  select_mood: { component: PsychologySelectMoodOfDay, title: 'Seleccionar ánimo del día', points: 10 },
  free_text: { component: PsychologyFreeTextResponse, title: 'Caja de texto libre', points: 20 },
  write_keywords: { component: PsychologyWriteFiveKeywords, title: 'Escribir 5 palabras claves', points: 20 },
  sleep_questions: { component: PsychologyAnswerSleepQuestions, title: 'Responder 3 preguntas de descanso', points: 10 },
  gratitude_diary: { component: PsychologyGratitudeDiary, title: 'Diario de gratitud', points: 15 },
  identify_emotion: { component: PsychologyIdentifyEmotion, title: 'Identificar emoción', points: 15 },
  blow_candles: { component: SpeechBlowCandles, title: 'Soplar velitas', points: 10 },
  diaphragmatic_breathing: { component: SpeechDiaphragmaticBreathing, title: 'Respiración diafragmática', points: 10 },
  facial_praxis: { component: SpeechFacialPraxis, title: 'Praxias faciales', points: 15 },
  repeat_words: { component: SpeechRepeatWords, title: 'Repetir palabras', points: 20 },
  tongue_palate_press: { component: SpeechTonguePalatePress, title: 'Lengua contra paladar', points: 10 },
  animal_sounds: { component: SpeechAnimalSounds, title: 'Sonidos de animales', points: 15 },
  name_objects: { component: SpeechNameObjects, title: 'Nombrar imágenes de objetos', points: 20 },
  complete_sentences: { component: SpeechCompleteSentences, title: 'Completar frases', points: 15 },
  tongue_twisters: { component: SpeechTongueTwisters, title: 'Decir trabalenguas cortos', points: 15 },
  knee_flex_extension: { component: KinesiologyKneeFlexExtension, title: 'Flexo-extensión de rodilla sentado', points: 10 },
  leg_raise: { component: KinesiologyLegRaise, title: 'Elevación de pierna recta acostado', points: 15 },
  glute_bridge: { component: KinesiologyGluteBridge, title: 'Puente de glúteos', points: 15 },
  quadriceps_isometric: { component: KinesiologyQuadricepsIsometric, title: 'Isométricos de cuádriceps', points: 10 },
  assisted_squat: { component: KinesiologyAssistedSquat, title: 'Sentadilla asistida', points: 15 },
  modified_plank: { component: KinesiologyModifiedPlank, title: 'Plancha frontal modificada', points: 20 },
  tip_toe_heel_walk: { component: KinesiologyTipToeHeelWalk, title: 'Caminata punta y talón', points: 10 },
  shoulder_external_rotation: { component: KinesiologyShoulderExternalRotation, title: 'Rotación externa de hombro con banda', points: 15 },
  button_fastening: { component: OTButtonFastening, title: 'Abrochar y desabrochar botones', points: 20 },
  cup_tower: { component: OTCupTower, title: 'Torre de vasos', points: 15 },
  transfer_grains: { component: OTTransferGrains, title: 'Trasvasar arroz o porotos', points: 15 },
  fold_clothes: { component: OTFoldClothes, title: 'Doblar ropa', points: 10 },
  open_close_jars: { component: OTOpenCloseJars, title: 'Abrir y cerrar frascos', points: 15 },
  tie_shoelaces: { component: OTTieShoelaces, title: 'Atarse los cordones', points: 20 },
  cut_figures: { component: OTCutFigures, title: 'Recortar figuras con tijera', points: 20 },
};

const registryById = {
  1: registryByType.write_objects,
  2: registryByType.select_mood,
  3: registryByType.free_text,
  4: registryByType.write_keywords,
  5: registryByType.sleep_questions,
  6: registryByType.blow_candles,
  7: registryByType.diaphragmatic_breathing,
  8: registryByType.facial_praxis,
  9: registryByType.repeat_words,
  10: registryByType.tongue_palate_press,
  11: registryByType.animal_sounds,
  12: registryByType.name_objects,
  13: registryByType.complete_sentences,
  14: registryByType.tongue_twisters,
  15: registryByType.gratitude_diary,
  16: registryByType.identify_emotion,
  17: registryByType.knee_flex_extension,
  18: registryByType.leg_raise,
  19: registryByType.glute_bridge,
  20: registryByType.quadriceps_isometric,
  21: registryByType.assisted_squat,
  22: registryByType.modified_plank,
  23: registryByType.tip_toe_heel_walk,
  24: registryByType.shoulder_external_rotation,
  25: registryByType.button_fastening,
  26: registryByType.cup_tower,
  27: registryByType.transfer_grains,
  28: registryByType.fold_clothes,
  29: registryByType.open_close_jars,
  30: registryByType.tie_shoelaces,
  31: registryByType.cut_figures,
};

export function getExerciseConfig(exercise) {
  const type = typeof exercise === 'string'
    ? exercise
    : exercise?.type ?? exercise?.Type;

  if (type && registryByType[type]) {
    return registryByType[type];
  }

  const exerciseId = typeof exercise === 'object'
    ? exercise?.id ?? exercise?.Id ?? exercise?.exerciseId ?? exercise?.ExerciseId
    : exercise;

  return registryById[Number(exerciseId)] ?? null;
}
