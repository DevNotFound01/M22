// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCWikiPacket : IMessage<GCWikiPacket>
    {
        private static readonly MessageParser<GCWikiPacket> _parser = new MessageParser<GCWikiPacket>(() => new GCWikiPacket());
        
        public static MessageParser<GCWikiPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCWikiPacket() { OnConstruction(); }

        partial void OnConstruction();

        private ulong ret_id_;
        public ulong RetId
        {
            get { return ret_id_; }
            set { ret_id_ = value; }
        }

        private uint vnum_;
        public uint Vnum
        {
            get { return vnum_; }
            set { vnum_ = value; }
        }

        private TWikiInfoTable wiki_info_;
        public TWikiInfoTable WikiInfo
        {
            get { return wiki_info_; }
            set { wiki_info_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TWikiItemOriginInfo> origin_infos_ = new Google.Protobuf.Collections.RepeatedField<TWikiItemOriginInfo>();
        public Google.Protobuf.Collections.RepeatedField<TWikiItemOriginInfo> OriginInfos { get { return origin_infos_; } }

        public GCWikiPacket Clone() { return new GCWikiPacket(this); }

        public GCWikiPacket(GCWikiPacket other) : this()
        {
            ret_id_ = other.ret_id_;
            vnum_ = other.vnum_;
            wiki_info_ = other.wiki_info_;
            origin_infos_.Add(other.origin_infos_);
        }

        public override bool Equals(object other) { return Equals(other as GCWikiPacket); }
        
        public bool Equals(GCWikiPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCWikiPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
