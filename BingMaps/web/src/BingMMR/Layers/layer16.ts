export interface Layer16Options { visible: boolean; opacity: number; }
export class Layer16 {
  public constructor(public readonly gl: WebGL2RenderingContext, public options: Layer16Options) {}
  public render(): void { if (!this.options.visible) return; this.gl.enable(this.gl.DEPTH_TEST); }
}
