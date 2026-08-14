import louie from './Louie.jpg'
import poe from './Poe.jpg'
import archie from './Archie.jpg'

export const clientImageOptions = [
  { key: 'Louie', src: louie, label: 'Louie' },
  { key: 'Poe', src: poe, label: 'Poe' },
  { key: 'Archie', src: archie, label: 'Archie' }
]

export function resolveClientImage(key) {
  const option = clientImageOptions.find(o => o.key === key)
  return option ? option.src : null
}
