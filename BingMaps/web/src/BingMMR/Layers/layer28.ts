export interface Layer28Options { visible: boolean; opacity: number; }
export class Layer28 {
  public constructor(public readonly gl: WebGL2RenderingContext, public options: Layer28Options) {}
  public render(): void { if (!this.options.visible) return; this.gl.enable(this.gl.DEPTH_TEST); }
}
