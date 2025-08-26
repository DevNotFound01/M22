// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TRefineMaterial : IMessage<TRefineMaterial>
    {
        private static readonly MessageParser<TRefineMaterial> _parser = new MessageParser<TRefineMaterial>(() => new TRefineMaterial());
        
        public static MessageParser<TRefineMaterial> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TRefineMaterial() { OnConstruction(); }

        partial void OnConstruction();

        private uint vnum_;
        public uint Vnum
        {
            get { return vnum_; }
            set { vnum_ = value; }
        }

        private uint count_;
        public uint Count
        {
            get { return count_; }
            set { count_ = value; }
        }

        public TRefineMaterial Clone() { return new TRefineMaterial(this); }

        public TRefineMaterial(TRefineMaterial other) : this()
        {
            vnum_ = other.vnum_;
            count_ = other.count_;
        }

        public override bool Equals(object other) { return Equals(other as TRefineMaterial); }
        
        public bool Equals(TRefineMaterial other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TRefineMaterial other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
