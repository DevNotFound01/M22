// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCSoulRefineInfoPacket : IMessage<GCSoulRefineInfoPacket>
    {
        private static readonly MessageParser<GCSoulRefineInfoPacket> _parser = new MessageParser<GCSoulRefineInfoPacket>(() => new GCSoulRefineInfoPacket());
        
        public static MessageParser<GCSoulRefineInfoPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCSoulRefineInfoPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vnum_;
        public uint Vnum
        {
            get { return vnum_; }
            set { vnum_ = value; }
        }

        private uint apply_type_;
        public uint ApplyType
        {
            get { return apply_type_; }
            set { apply_type_ = value; }
        }

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<int> apply_values_ = new Google.Protobuf.Collections.RepeatedField<int>();
        public Google.Protobuf.Collections.RepeatedField<int> ApplyValues { get { return apply_values_; } }

        private TRefineTable refine_;
        public TRefineTable Refine
        {
            get { return refine_; }
            set { refine_ = value; }
        }

        public GCSoulRefineInfoPacket Clone() { return new GCSoulRefineInfoPacket(this); }

        public GCSoulRefineInfoPacket(GCSoulRefineInfoPacket other) : this()
        {
            vnum_ = other.vnum_;
            apply_type_ = other.apply_type_;
            type_ = other.type_;
            apply_values_.Add(other.apply_values_);
            refine_ = other.refine_;
        }

        public override bool Equals(object other) { return Equals(other as GCSoulRefineInfoPacket); }
        
        public bool Equals(GCSoulRefineInfoPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCSoulRefineInfoPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
