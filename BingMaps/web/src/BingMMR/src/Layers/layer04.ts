export interface Layer04Options { visible: boolean; opacity: number; }
export class Layer04 {
  public constructor(public readonly gl: WebGL2RenderingContext, public options: Layer04Options) {}
  public render(): void { if (!this.options.visible) return; this.gl.enable(this.gl.DEPTH_TEST); }
}
